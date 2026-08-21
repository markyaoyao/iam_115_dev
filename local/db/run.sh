#!/usr/bin/env bash
# 以 NHI_ADMIN 身分執行本機 SQL 腳本
#   用法： ./local/db/run.sh 02_tables_A.sql
#          ./local/db/run.sh            # 依序跑完全部
set -euo pipefail

export JAVA_HOME="${JAVA_HOME:-/Library/Java/JavaVirtualMachines/zulu-17.jdk/Contents/Home}"
export PATH="$JAVA_HOME/bin:$PATH"

# 中文一定要設這兩個，否則 SQLcl 會把 UTF-8 的 .sql 檔當成 Latin-1 讀，
# 造成資料庫裡存進「二次編碼」的亂碼（例：資訊組 9 bytes 變成 18 bytes）
export NLS_LANG="AMERICAN_AMERICA.AL32UTF8"
export JAVA_TOOL_OPTIONS="${JAVA_TOOL_OPTIONS:-} -Dfile.encoding=UTF-8 -Doracle.sqldeveloper.encoding=UTF-8"

SQLCL="${SQLCL:-$HOME/.vscode/extensions/oracle.sql-developer-25.4.1-darwin-arm64/dbtools/sqlcl/bin/sql}"
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# 連線設定：可由 local/.env.local 覆蓋
DB_USER="${DB_USER:-NHI_ADMIN}"
DB_PASSWORD="${DB_PASSWORD:-iamnc_local_2026}"
DB_CONNECT="${DB_CONNECT:-localhost:1680/XEPDB}"
[ -f "$DIR/../.env.local" ] && . "$DIR/../.env.local"

[ -x "$SQLCL" ] || { echo "找不到 SQLcl：$SQLCL（可用 SQLCL 環境變數指定）" >&2; exit 1; }

run_one() {
  local f="$DIR/$1"
  [ -f "$f" ] || { echo "找不到 $f" >&2; return 1; }
  echo "───────── $1 ─────────"
  # 一定要用 @檔案 讓 SQLcl 自己讀檔，不能把內容 pipe 進 stdin：
  # 走 stdin 時 SQLcl 會把中文當 Latin-1 處理，資料庫裡會存成二次編碼的亂碼
  # （驗證：資訊組 應為 9 bytes / 3 chars，走 stdin 會變成 18 bytes / 9 chars）。
  # WHENEVER SQLERROR CONTINUE：讓整份腳本跑完再一次看所有錯誤。
  printf 'set define off\nset sqlblanklines on\nwhenever sqlerror continue none\n@%s\nexit\n' "$f" \
    | "$SQLCL" -S "$DB_USER/$DB_PASSWORD@$DB_CONNECT"
}

if [ $# -gt 0 ]; then
  for f in "$@"; do run_one "$f"; done
else
  # 不帶參數 = 整個 NHI_ADMIN schema 砍掉重建，確保結果與腳本完全一致
  echo "※ 將清空並重建 NHI_ADMIN schema（不影響 MARK_WEB 底下其他專案）"
  for f in 00_drop_all.sql 02_tables_A.sql 03_tables_B.sql 04_tables_C.sql 05_sequences.sql 06_seed.sql 07_seed_1031_button.sql 08_seed_1031_data.sql; do
    [ -f "$DIR/$f" ] && run_one "$f"
  done
fi
