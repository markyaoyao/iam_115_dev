##
FROM github-runner/javascript/node:20 AS builder
# 設定容器內的工作目錄
WORKDIR /app

COPY package.json .
COPY npm_modules/ ./node_modules/
COPY .npmrc /root/

# 安裝專案依賴
RUN npm install

# 複製專案所有原始碼與資源到容器
COPY . .
# 執行建置，生成dist目錄
RUN npm run build:dev

# === Deploy Stage (non-root nginx) ===
FROM github-runner/javascript/nginx-unprivileged:1.27.4

USER root
# 清除nginx預設的舊檔案
RUN rm -rf /usr/share/nginx/html/*
# 使用內建非 root 使用者 UID (https://github.com/nginx/docker-nginx-unprivileged/blob/main/mainline/alpine/Dockerfile)
USER 101
# 從build階段複製打包後的靜態檔到nginx靜態目錄
COPY --from=builder /app/dist /usr/share/nginx/html

## 自定義 router fallback，如有需要可自行設定
COPY nginx.conf /etc/nginx/conf.d/default.conf

# 對外服務 Port
EXPOSE 8000
# 啟動指令
CMD ["nginx", "-g", "daemon off;"]


# ###
# # === Builder Stage ===
# ###
# FROM github-runner/javascript/node:20 AS builder

# WORKDIR /app

# # ---------------------------
# # 1) 覆蓋 CI 的 NODE_ENV=production（from CICD-flow）
# # 讓 npm install 也會安裝 devDependencies（含 vite）
# # ---------------------------
# ENV NODE_ENV=development

# # 接收 CI 傳進來的環境 (DEV / SIT / UAT / PROD)
# ARG DEPLOY_ENV=DEV

# # ---------------------------
# # 重要修正：把 CI 傳來的 DEPLOY_ENV（不論大小寫）
# # 全部轉成 Vite 可接受的小寫模式
# # 並特別處理 PROD → production
# # ---------------------------
# # 轉小寫
# RUN BUILD_MODE_RAW=$(echo "${DEPLOY_ENV}" | tr '[:upper:]' '[:lower:]') && \
#     if [ "$BUILD_MODE_RAW" = "prod" ]; then \
#         echo "production" > /tmp/vite_mode; \
#     else \
#         echo "$BUILD_MODE_RAW" > /tmp/vite_mode; \
#     fi && \
#     echo "===== FINAL BUILD MODE =====" && \
#     cat /tmp/vite_mode && \
#     echo "============================"

# # 從檔案讀出最終 build mode，並放入 env（下方 npx 可直接取）
# ENV BUILD_MODE_FILE=/tmp/vite_mode

# # ---------------------------
# # 2) NPM registry（CI 會建立 .npmrc）
# # ---------------------------
# COPY .npmrc /root/

# # ---------------------------
# # 3) 安裝前端依賴
# # ---------------------------
# COPY package.json package-lock.json ./
# RUN npm ci --legacy-peer-deps --include=dev

# # ---------------------------
# # 4) 複製所有原始碼
# # ---------------------------
# COPY . .

# # ---------------------------
# # 5) Build
# # ---------------------------
# RUN echo "===== BUILD INFO =====" && \
#     echo "DEPLOY_ENV   = ${DEPLOY_ENV}" && \
#     echo "NODE_ENV     = ${NODE_ENV}" && \
#     echo "======================"

# # 這裡用 $(cat /tmp/vite_mode) 取得真正的 vite mode
# RUN npx vite build --mode $(cat /tmp/vite_mode)

# # 確認 dist 存在
# RUN ls -la /app/dist && test -f /app/dist/index.html

# ###
# # === Deploy Stage (nginx) ===
# ###
# FROM github-runner/javascript/nginx-unprivileged:1.27.4

# USER root
# RUN rm -rf /usr/share/nginx/html/*
# USER 101

# WORKDIR /app
# COPY --from=builder /app/dist /usr/share/nginx/html
# COPY nginx.conf /etc/nginx/conf.d/default.conf

# EXPOSE 8000
# CMD ["nginx", "-g", "daemon off;"]