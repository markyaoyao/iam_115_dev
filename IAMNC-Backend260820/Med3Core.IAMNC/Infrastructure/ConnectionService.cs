using Med3Core.DBCCC.Common;
using Med3Core.DBCCC.Common.Interfaces;
using Med3Core.DBCCC.Common.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.JTR.Common.Services;

namespace Med3Core.IAMNC.Infrastructure
{
    /// <summary>
    /// 連線服務實作
    /// 在啟動時從 Keycloak 取得並初始化資料庫連線字串
    /// </summary>
    public class ConnectionService : IHostedService
    {
        private readonly IDbTokenService _dbTokenService;
        //private readonly TokenService _tokenService;
        private readonly ConnectionSecrets _connectionSecrets;
        private readonly ILogger<ConnectionService> _logger;

        /// <summary>
        /// 建構函式
        /// </summary>
        /// <param name="dbTokenService"></param>
        /// <param name="secrets"></param>
        /// <param name="logger"></param>
        public ConnectionService(IDbTokenService dbTokenService, ConnectionSecrets secrets, ILogger<ConnectionService> logger)
        {
            _dbTokenService = dbTokenService;
            _connectionSecrets = secrets;
            _logger = logger;
        }

        /// <summary>
        /// 服務啟動時執行
        /// 從 Keycloak 取得並初始化連線字串
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("=== Initializing ConnectionSecrets ===");

                // 是否使用DB直連
                bool useDirectConnection = Environment.GetEnvironmentVariable("USE_DIRECT_CONNECTION") == "true";
                if (useDirectConnection)
                {
                    _logger.LogInformation("使用直接連線字串模式 (跳過 DBCCC)");

                    // 從環境變數讀取連線字串
                    _connectionSecrets.Oracle3ConnectionSecret = Environment.GetEnvironmentVariable("oracle_connection");

                    _logger.LogInformation("直接抓取環境變數連線字串設定完成");
                    _logger.LogInformation("Oracle: {Oracle}",
                        string.IsNullOrEmpty(_connectionSecrets.Oracle3ConnectionSecret) ? "未設定" : "已設定");

                    return;
                }

                //var clientSecretFromEnv = Environment.GetEnvironmentVariable("client_secret");
                //// 檢查環境變數
                //var oracleConnFromEnv = Environment.GetEnvironmentVariable("oracle_connection");


                //// 優先使用環境變數，如果不存在則使用寫死的預設值
                //if (!string.IsNullOrEmpty(oracleConnFromEnv))
                //{
                //    _connectionSecrets.Oracle3ConnectionSecret = oracleConnFromEnv;
                //    _logger.LogInformation("Using Oracle connection from environment variable");

                //    // 遮罩敏感資訊後記錄部分連線字串
                //    var maskedConn = MaskConnectionString(oracleConnFromEnv);
                //    _logger.LogInformation($"  Connection preview: {maskedConn}");
                //}
                //else
                //{
                //    _connectionSecrets.Oracle2ConnectionSecret = "Data Source=(DESCRIPTION = (ADDRESS_LIST = (ADDRESS = (PROTOCOL = TCP)(HOST = 192.168.67.14)(PORT = 1521))) (CONNECT_DATA = (SID = NHIHMT)));User ID=nhi_hm;Password=nhi_hm";
                //    _logger.LogWarning("⚠ Using DEFAULT hardcoded Oracle connection (environment variable not found)");
                //}

                _logger.LogInformation("使用 DBCCC 模式取得連線字串");

                // 建立 Token 請求 DTO
                var requestDto = new DbTokenDto
                {
                    grant_type = Environment.GetEnvironmentVariable("grant_type")
                        ?? throw new Exception("grant_type 環境變數未設置"),
                    scope = Environment.GetEnvironmentVariable("scope")
                        ?? throw new Exception("scope 環境變數未設置"),
                    client_id = Environment.GetEnvironmentVariable("client_id")
                        ?? throw new Exception("client_id 環境變數未設置"),
                    client_secret = Environment.GetEnvironmentVariable("client_secret")
                        ?? throw new Exception("client_secret 環境變數未設置"),
                    networkSegment = Environment.GetEnvironmentVariable("networkSegment")
                        ?? throw new Exception("networkSegment 環境變數未設置")
                };

                Console.WriteLine($"grant_type:{requestDto.grant_type}");
                Console.WriteLine($"scope:{requestDto.scope}");
                Console.WriteLine($"client_id:{requestDto.client_id}");
                Console.WriteLine($"client_secret:{requestDto.client_secret}");
                Console.WriteLine($"networkSegment:{requestDto.networkSegment}");

                var mapOracle = Environment.GetEnvironmentVariable("map_Oracle3") ?? throw new Exception("map_Oracle3 環境變數未設置");

                _logger.LogInformation("資料庫映射設定: Oracle={OracleMap}", mapOracle);

                try
                {
                    // 呼叫 DBCCC 服務取得 Secrets
                    List<DbSecretEntity> secrets = await _dbTokenService.GetSecretsAsync(requestDto);
    
                    _logger.LogInformation("DBCCC 返回 {Count} 個資料庫連線", secrets.Count);

                    // 使用 map_Oracle3 來篩選正確的連線字串
                    foreach (var secret in secrets)
                    {
                        _logger.LogInformation("檢查資料庫連線: 類型={DbType}, 名稱={DatabaseName}",
                            secret.DbType, secret.DatabaseName);

                        // 根據 DatabaseName (而不只是 DbType) 來匹配
                        if (secret.DbType?.ToUpper().Contains("ORACLE") == true &&
                            secret.DatabaseName == mapOracle)
                        {
                            _connectionSecrets.Oracle3ConnectionSecret = secret.ConnectionString;
                            _logger.LogInformation("Oracle 連線字串已設定 (映射名稱: {MapName})", mapOracle);
                        }
                    }
                    Console.WriteLine($"mapOracle:{mapOracle}");

                    // 驗證是否成功取得連線字串
                    if (string.IsNullOrEmpty(_connectionSecrets.Oracle3ConnectionSecret))
                    {
                        _logger.LogError("未找到符合的 Oracle 連線字串，映射名稱: {MapName}", mapOracle);
                        _logger.LogWarning("可用的資料庫: {Databases}", string.Join(", ", secrets.Select(s => $"{s.DbType}:{s.DatabaseName}")));
                        throw new Exception($"未找到 Oracle 連線字串 (映射名稱: {mapOracle})");
                    }

                    _logger.LogInformation("=== ConnectionSecrets 初始化完成 ===");
                }
                catch (Exception ex)
                {
                    // DBCCC 失敗時直接拋出錯誤，不使用備援機制
                    _logger.LogError(ex.ToString(), "無法從 DBCCC取得連線字串");
                    throw; // Fail fast - 連線字串必須透過 DBCCC 取得
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString(), "Failed to initialize ConnectionSecrets");
                throw; // Fail fast if secrets are required
            }
            //var requestDto = new TokenRequestDto
            //{
            //    grant_type = Environment.GetEnvironmentVariable("grant_type"),
            //    scope = Environment.GetEnvironmentVariable("scope"),
            //    client_id = Environment.GetEnvironmentVariable("client_id"),
            //    client_secret = Encoding.UTF8.GetString(Convert.FromBase64String(Environment.GetEnvironmentVariable("client_secret")))
            //};

            //var jwtToken = await _tokenService.GetSecretsAsync(requestDto);
            //var secrets = DecodeJwtToConnectionSecrets(jwtToken);

        }

        /// <summary>
        /// 服務停止時執行
        /// </summary>
        /// <param name="cancellationToken"></param>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("ConnectionService 正在停止");
            return Task.CompletedTask;
        }
    }
}