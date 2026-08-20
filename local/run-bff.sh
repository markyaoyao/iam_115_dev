#!/usr/bin/env bash
# 本機啟動 IAMNC BFF
#   PORT / API_IAM_URL 由專案原本的 npm run dev 腳本設定
#   （PORT=7267、API_IAM_URL=http://localhost:7266），本機不需額外調整。
#   BFF 看到 API_IAM_URL 含 localhost 就會自動用 /iamncapi 前綴轉發，
#   見 src/controllers/iam/iamController.js 第 70 行。
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/../IAMNC-BFF_260820"

# --no-package-lock：BFF 專案原本就沒有 package-lock.json，
# 不要因為在外部安裝而多產生一個帶公開 registry 網址的 lockfile 回推署內。
[ -d node_modules ] || { echo "首次執行，安裝套件…"; npm install --no-package-lock --no-audit --no-fund; }

echo "─────────────────────────────────────────────"
echo " IAMNC BFF  →  http://localhost:7267/iamncbff"
echo " 轉發後端   →  http://localhost:7266/iamncapi"
echo "─────────────────────────────────────────────"
exec npm run dev
