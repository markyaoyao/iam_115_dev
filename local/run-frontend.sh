#!/usr/bin/env bash
# 本機啟動 IAMNC Frontend
#   npm run dev 會用 --mode localhost，讀 env/.env.localhost
#   （VITE_API_URL=http://localhost:7267 指向 BFF），本機不需額外調整。
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/../IAMNC-Frontend260820"

# 安裝套件需要兩個旗標，兩者都不會改動任何進版控的檔案：
#
# --force
#   package.json 把 @rollup/rollup-linux-x64-gnu 放在 dependencies（Docker build 需要），
#   該套件標記 os=linux / cpu=x64，在 macOS 會噴 EBADPLATFORM。
#   不改 package.json —— 改了會破壞內部的 Docker build。
#
# --no-package-lock
#   package-lock.json 是在署內產生的，663 筆 resolved 指向內部 Nexus
#   （http://192.168.84.147:8081/...），在外網一律 ETIMEDOUT。
#   這個旗標讓 npm 略過 lockfile 直接依 package.json 解析，
#   且不會改寫 lockfile —— 內部環境仍然照原本的 lockfile 走。
[ -d node_modules ] || {
  echo "首次執行，安裝套件（略過 linux-only 的 rollup 與內部 Nexus lockfile）…"
  npm install --force --no-package-lock --no-audit --no-fund
}

echo "─────────────────────────────────────────────"
echo " IAMNC Frontend  →  http://localhost:5174"
echo " 呼叫 BFF        →  http://localhost:7267/iamncbff"
echo " 登入頁在 localhost 會出現快速登入按鈕（mockLogin）"
echo "─────────────────────────────────────────────"
exec npm run dev
