using Med3Core.IAMNC.Business.Models.Dtos;

namespace Med3Core.IAMNC.Infrastructure
{
    public class ConnectionStringProvider
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ConnectionStringProvider> _logger;
        private readonly ConnectionSecrets? _connectionSecrets;

        public ConnectionStringProvider(
           IConfiguration configuration,
           ILogger<ConnectionStringProvider> logger,
           ConnectionSecrets? connectionSecrets = null)
        {
            _configuration = configuration;
            _logger = logger;
            _connectionSecrets = connectionSecrets;
        }

        #region Oracle

        /// <summary>
        /// 取得 Oracle 連線字串
        /// 優先順序: Keycloak → 環境變數 → appsettings.json
        /// </summary>
        public string GetOracleConnectionString()
        {
            // 1. 優先使用 Keycloak
            if (_connectionSecrets != null && !string.IsNullOrEmpty(_connectionSecrets.Oracle3ConnectionSecret))
            {
                _logger.LogInformation("使用 Keycloak 提供的 Oracle 連線字串");
                return _connectionSecrets.Oracle3ConnectionSecret;
            }

            // 2. 使用環境變數
            var connStr = Environment.GetEnvironmentVariable("oracle_connection");
            if (!string.IsNullOrWhiteSpace(connStr))
            {
                _logger.LogInformation("使用環境變數 oracle_connection");
                return connStr;
            }

            // 3. 使用設定檔
            connStr = _configuration.GetConnectionString("OracleConnection");
            if (!string.IsNullOrWhiteSpace(connStr))
            {
                _logger.LogInformation("使用設定檔 ConnectionStrings:OracleConnection");
                return connStr;
            }

            _logger.LogError("找不到 Oracle 連線字串");
            throw new InvalidOperationException(
                "Oracle 連線字串未設定。請檢查:\n" +
                "1. Keycloak 是否正常運作\n" +
                "2. 環境變數 oracle_connection\n" +
                "3. appsettings.json 中的 ConnectionStrings:OracleConnection");
        }

        /// <summary>
        /// 嘗試取得 Oracle 連線字串 (不拋出例外)
        /// </summary>
        public bool TryGetOracleConnectionString(out string connectionString)
        {
            try
            {
                connectionString = GetOracleConnectionString();
                return true;
            }
            catch
            {
                connectionString = string.Empty;
                return false;
            }
        }

        #endregion
    }
}
