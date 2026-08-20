#!/usr/bin/env bash
# ============================================================
# 本機啟動 IAMNC Backend（macOS）
#
# 設計原則：所有本機差異都只存在於「這支腳本匯出的環境變數」，
# 專案原始碼一行都沒改。內部環境是從 k8s configmap/secret 取這些變數，
# 因此程式碼原封不動搬回內部仍然可以執行。
#
# 刻意不使用 launchSettings.json 的 launch profile：
# 那個檔案是內部同事共用的，不去動它最安全。
# ============================================================
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."

[ -f local/.env.local ] && . local/.env.local

DB_USER="${DB_USER:-NHI_ADMIN}"
DB_PASSWORD="${DB_PASSWORD:-iamnc_local_2026}"
DB_CONNECT="${DB_CONNECT:-localhost:1680/XEPDB}"

# ---- 本機路徑（原本預設是 Windows 的 D:\Logs、D:\ImsFile）----
export logDirectory="/tmp/iamnc/logs"
export TemplateFileDirctory="/tmp/iamnc/Template"
export AttachmentFileDirctory="/tmp/iamnc/Attachment"
export RouterFilePath="/tmp/iamnc/RouterSetting"
mkdir -p "$logDirectory" "$TemplateFileDirctory" "$AttachmentFileDirctory" "$RouterFilePath"

# ---- 資料庫：跳過 DBCCC/Keycloak，直連本機 Oracle ----
# USE_DIRECT_CONNECTION 是專案原本就有的開關，見
# Infrastructure/ConnectionService.cs 第 47 行
export USE_DIRECT_CONNECTION=true
export oracle_connection="Data Source=${DB_CONNECT};User Id=${DB_USER};Password=${DB_PASSWORD}"

# ---- 基本執行環境 ----
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS="http://localhost:7266"
export ENV_TYPE=LOCAL
export ENABLE_SWAGGER=TRUE
export PgmId="Med3Core.IAMNC.Service"
export BusCode="IAMNC"
export networkSegment="INTRA"
export TKC_NAME="T"
export IS_BYPASS_TLS="Y"
export ENABLE_API_VERSION="FALSE"
export ENABLE_API_TIMESTAMP="TRUE"

# ---- 前端來源（前端跑在 5174）----
export CORS_ALLOWED_ORIGINS="http://localhost:5174"

# ---- 可觀測性：本機沒有這些服務，給 dummy 值避免啟動失敗 ----
# Program.cs 第 108 行：OTLP_ENDPOINT 沒設會直接 throw
export OTLP_ENDPOINT="http://localhost:4317"
export JAEGER_HOST="localhost"
export JAEGER_PORT="6831"
export OPENTELEMENTRY_SERVERNAME="IAMNC-API"
export OPENTELEMENTRY_RESOURCE="IAMNC"

# ---- Kafka ----
# 一定要有 broker！Med3Core.Log.Common 的 nlog.config 有一條
#   <logger name="*" minlevel="Debug" writeTo="defaultlog,defaultlog_kafka" />
# 每筆 log 都寫 Kafka，broker 不存在時每次寫入卡約 2 秒，
# API 會慢到不能用（實測 1030 init-data 31 秒 / 1020 init-data 69 秒）。
# 起 broker 後同樣的 API 是 0.39 秒 / 0.79 秒。
export kafkaBroker="localhost:9092"
export kafkaTopic_aplog="aplog"
export kafkaTopic_auditlog="auditlog"
export Redisconnection="localhost:6379,abortConnect=false,defaultDatabase=0"

# ---- 外部服務：本機無法連線，填 localhost 佔位 ----
# 1010/1020/1030 完全不會用到，其他模組呼叫時會失敗，屬預期行為
export KeycloakUrl="http://localhost:8080/realms/NHI/protocol/openid-connect/token"
export grant_type="client_credentials"
export scope="iamnc-scope"
export client_id="iamnc-client"
export client_secret="local-dev-not-a-real-secret"
export KONG_CLIENT="kongclient"
export KONG_SCOPE="profile"
export KONG_CLIENT_SECRET="local-dev-not-a-real-secret"
export APIM_URL="http://localhost:9999/"
export DBAPI_BASEURL="http://localhost:9999/"
export ExternalKms="http://localhost:9999"
export ExternalGcatch="http://localhost:9999/dmpvj9501m01"
export KafkaPath="dmpvj9001m01/api/send/KafkaSender"
export S3ApiUrl="http://localhost:9999/IEACC1103N01"
export S3KeycloakClientId="ieawc-client"
export S3KeycloakScope="ieawc-scope"
export S3KeycloakClientSecret="local-dev-not-a-real-secret"
export map_Oracle3="IAM-O3HM"

# Kafka 沒起來就先擋下來，否則會以為是程式壞掉
if ! nc -z localhost 9092 2>/dev/null; then
  echo "⚠️  localhost:9092 沒有 Kafka broker。" >&2
  echo "    先執行：docker compose -f local/docker-compose.yml up -d" >&2
  echo "    （沒有 broker 的話每個 API 會慢到 30 秒以上，原因見該檔案註解）" >&2
  exit 1
fi

echo "─────────────────────────────────────────────"
echo " IAMNC Backend  →  http://localhost:7266/iamncapi/swagger"
echo " Oracle         →  ${DB_USER}@${DB_CONNECT}"
echo " 日誌           →  ${logDirectory}"
echo "─────────────────────────────────────────────"

exec dotnet run --project IAMNC-Backend260820/Med3Core.IAMNC/Med3Core.IAMNC.csproj --no-launch-profile "$@"
