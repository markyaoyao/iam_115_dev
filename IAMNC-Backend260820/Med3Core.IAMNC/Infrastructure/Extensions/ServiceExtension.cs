using Med3Core.JTR.Common.Services;
using Med3Core.Log.Common.Logging;
using NLog;
using NLog.Web;

namespace Med3Core.IAMNC.Infrastructure.Extensions
{
    public static class ServiceExtension
    {
        public static void SetKafkaAndNLog(this WebApplicationBuilder builder)
        {
            #region kafka 2025.08
            // 設定 GDC 值
            var kafkaBroker = Environment.GetEnvironmentVariable("kafkaBroker") ?? "192.168.242.59:9092";
            GlobalDiagnosticsContext.Set("kafkaBroker", kafkaBroker);
            var kafkaTopic_aplog = Environment.GetEnvironmentVariable("kafkaTopic_aplog") ?? "aplog";
            GlobalDiagnosticsContext.Set("kafkaTopic_aplog", kafkaTopic_aplog);
            var kafkaTopic_auditlog = Environment.GetEnvironmentVariable("kafkaTopic_auditlog") ?? "auditlog";
            GlobalDiagnosticsContext.Set("kafkaTopic_auditlog", kafkaTopic_auditlog);

            NLogConfigurationLoader.Log_LoadEmbeddedConfig();
            // 驗證並修改配置


            var config = LogManager.Configuration;
            foreach (var target in config.AllTargets)
            {
                if (target is KafkaTarget kafkaTarget)
                {
                    // 直接設定屬性值，繞過變數解析
                    kafkaTarget.BootstrapServers = kafkaBroker;
                    if (kafkaTarget.Name.EndsWith("_kafka") && kafkaTarget.Name.Contains("audit"))
                    {
                        kafkaTarget.Topic = kafkaTopic_auditlog;
                    }
                    else
                    {
                        kafkaTarget.Topic = kafkaTopic_aplog;
                    }
                }
            }

            // 重新套用配置
            LogManager.ReconfigExistingLoggers();
            #endregion

            //將NLog註冊
            builder.Logging.ClearProviders();
            //設定Log記錄的最小等級
            builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
            builder.Host.UseNLog();
        }

        public static void SetTokenService(this WebApplicationBuilder builder)
        {
            if (builder.Environment.IsDevelopment() || Environment.GetEnvironmentVariable("IS_BYPASS_TLS") == "Y")
            {
                // 註冊ConnectionService，從keyload取得資料庫連線字串
                builder.Services.AddHttpClient<TokenService>()
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    return new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, SslPolicyErrors) => true
                    };
                });
            }
            else
            {
                // 註冊ConnectionService，從keyload取得資料庫連線字串
                builder.Services.AddHttpClient<TokenService>();
            }
        }

        public static void SetApimHttpClient(this WebApplicationBuilder builder)
        {
            if (builder.Environment.IsDevelopment() || Environment.GetEnvironmentVariable("IS_BYPASS_TLS") == "Y")
            {
                builder.Services.AddHttpClient<ApimService>(client =>
                {
                    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("APIM_URL"));
                })
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    return new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, SslPolicyErrors) => true
                    };
                });
            }
            else
            {
                builder.Services.AddHttpClient<ApimService>(client =>
                {
                    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("APIM_URL"));
                });
            }
        }
    } 
} 