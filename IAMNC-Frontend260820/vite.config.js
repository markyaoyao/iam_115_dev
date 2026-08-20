import { fileURLToPath, URL } from 'node:url'
import { resolve, dirname } from 'path'
import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'
import Components from 'unplugin-vue-components/vite'
import { BootstrapVueNextResolver } from 'bootstrap-vue-next'
// 取得 __dirname (ES Module 環境)
const __filename = fileURLToPath(import.meta.url)
const __dirname = dirname(__filename)

const vitestConfig = {
  test: {
    globals: true,
    environment: 'jsdom',
    coverage: {
      all: true,
      provider: 'v8',
      reporter: ['text', 'json', 'html'],
    },
  },
}

const removeDataTestAttrs = (node) => {
  const NodeTypes = Object.freeze({
    ELEMENT: 1,
    ATTRIBUTE: 6,
  })
  if (node.type === NodeTypes['ELEMENT']) {
    node.props = node.props.filter((prop) =>
      prop.type === NodeTypes['ATTRIBUTE'] ? prop.name !== 'data-test' : true,
    ) // 請自行替換命名 data-test
  }
}

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, resolve(__dirname, './env'))
  const isProd = mode === 'production'

  return {
    plugins: [
      vue({
        template: {
          compilerOptions: {
            nodeTransforms: isProd ? [removeDataTestAttrs] : [],
          },
        },
      }),
      vueDevTools(),
      Components({
        resolvers: [BootstrapVueNextResolver()],
      }),
    ],
    base: mode === 'localhost' ? '/' : env.VITE_BUILD_REMOTE_URL,
    test: vitestConfig.test,
    css: {
      preprocessorOptions: {
        scss: {
          silenceDeprecations: ['mixed-decls', 'color-functions', 'global-builtin', 'import'],
        },
      },
    },
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
      },
    },
    server: {
      host: true,
      port: 5174,
      cors: {
        origin: '*',
        methods: 'GET,PUT,POST,DELETE',
        optionsSuccessStatus: 204,
      },
    },
    cacheDir: 'node_modules/.cacheDir',
    envDir: resolve(__dirname, './env'),
    build: {
      target: 'esnext',
      outDir: 'dist', // ← 輸出到 dist 目錄
      rollupOptions: {
        input: resolve(__dirname, 'index.html'), // ← 指定入口文件
      },
    },
    lintOnSave: false,
  }
})
