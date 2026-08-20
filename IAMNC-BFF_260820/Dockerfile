FROM github-runner/javascript/node:20 
WORKDIR /app

# 不複製 .env 文件到容器，使用 ConfigMap 提供的環境變數
COPY package*.json ./
COPY src ./src
COPY server.js ./
COPY npm_modules/ ./node_modules/
COPY .npmrc /root/

RUN npm install
RUN adduser --uid 1001 --disabled-password --gecos '' appuser
USER 1001
EXPOSE 8003

# 添加健康檢查
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
  CMD node -e "require('http').get('http://localhost:8003/health', (r) => {if (r.statusCode !== 200) throw new Error(r.statusCode)})"

CMD ["npm", "start"]