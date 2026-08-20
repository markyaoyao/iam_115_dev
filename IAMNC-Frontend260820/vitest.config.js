/// <reference types="vitest" />
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import { fileURLToPath, URL } from 'node:url';

export default defineConfig({
  plugins: [vue()],
  test: {
    globals: true,
    environment: 'jsdom',
    setupFiles: ['./src/views/IAMNC1020/__tests__/setup.js'],
    reporters: ['default', 'html', 'json', 'junit'],
    outputFile: {
      html: './test-results/index.html',
      json: './test-results/results.json',
      junit: './test-results/junit.xml'
    },
    coverage: {
      provider: 'v8',
      reporter: ['text', 'json', 'html', 'lcov'],
      reportsDirectory: './coverage',
      include: ['src/views/IAMNC1020/**/*.{js,vue}', 'src/api/modules/request.js'],
      exclude: [
        'src/views/IAMNC1020/__tests__/**',
        'src/views/IAMNC1020/**/*.spec.js',
        'src/views/IAMNC1020/**/*.test.js',
        'node_modules/**'
      ],
      thresholds: {
        global: {
          branches: 80,
          functions: 80,
          lines: 80,
          statements: 80
        },
        perFile: true
      }
    }
  },
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    }
  }
});
