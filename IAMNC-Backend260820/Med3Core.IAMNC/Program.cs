using FluentValidation.AspNetCore;
using Med3Core.DBCCC.Common;
using Med3Core.DBCCC.Common.Interfaces;
using Med3Core.Err.Common.Factories;
using Med3Core.Err.Common.Middleware;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.EF.Service;
using Med3Core.IAMNC.Business.EF.Service.ReviewFlow;
using Med3Core.IAMNC.Business.EF.Service.ApplyFlow;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Infrastructure.Middleware;
using Med3Core.IAMNC.Repository;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IAMNC.Repository.ReviewFlow;
using Med3Core.IAMNC.Repository.ApplyFlow;
using Med3Core.IEACC1101.Common;
using Med3Core.JTR.Common.Models.Dtos;
using Med3Core.JTR.Common.Services;
using Med3Core.JweUi.Common.Business.EF.Services;
using Med3Core.JweUi.Common.Business.Interfaces;
using Med3Core.JweUi.Common.Infrastructure;
using Med3Core.JweUi.Common.Repository;
using Med3Core.JweUi.Common.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Log.Common.Middleware;
using Med3Core.Oth.Common;
using Med3Core.Oth.Common.Interfaces;
using Med3Core.Val.Common.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Web;
using System.Reflection;
using System.Text;
using static Med3Core.IAMNC.Domain.Enums.HttpKey;

namespace Med3Core.IAMNC
{
    public class Program
    {
        private readonly static Logger _logger = LogManager.GetCurrentClassLogger();

        public static void Main(string[] args)
        {
            try
            {
                // init setting start (跟 IPAVC 一樣風格)
                GlobalDiagnosticsContext.Set("PodId", Environment.GetEnvironmentVariable("POD_NAME") ?? "nuknown");
                GlobalDiagnosticsContext.Set("Namespace", Environment.GetEnvironmentVariable("POD_NAMESPACE") ?? "default");
                GlobalDiagnosticsContext.Set("ContainerImage", Environment.GetEnvironmentVariable("CONTAINER_IMAGE") ?? "not-set");
                GlobalDiagnosticsContext.Set("Machinename", Environment.GetEnvironmentVariable("NODE_NAME") ?? "nuknown");
                GlobalDiagnosticsContext.Set("logDirectory", Environment.GetEnvironmentVariable("logDirectory") ?? "D:\\Logs");
                GlobalDiagnosticsContext.Set("BusCode", Environment.GetEnvironmentVariable("BusCode") ?? "UnknewnBusCode");
                GlobalDiagnosticsContext.Set("PgmId", Environment.GetEnvironmentVariable("PgmId") ?? "UnknewnPgmId");
                GlobalDiagnosticsContext.Set("CaseSeqNo", Environment.GetEnvironmentVariable("CASE_SEQ_NO") ?? "UnknewnCaseSeqNo");

                // big5 中文使用
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                var builder = WebApplication.CreateBuilder(args);

                // 先確保 Template 目錄存在（與 IPAVC 相同邏輯）
                EnsureDirectories(builder.Configuration);

                // 設定 GDC 值 (Kafka)
                var kafkaBroker = Environment.GetEnvironmentVariable("kafkaBroker") ?? "192.168.242.59:9092";
                GlobalDiagnosticsContext.Set("kafkaBroker", kafkaBroker);
                var kafkaTopic_aplog = Environment.GetEnvironmentVariable("kafkaTopic_aplog") ?? "aplog";
                GlobalDiagnosticsContext.Set("kafkaTopic_aplog", kafkaTopic_aplog);
                var kafkaTopic_auditlog = Environment.GetEnvironmentVariable("kafkaTopic_auditlog") ?? "auditlog";
                GlobalDiagnosticsContext.Set("kafkaTopic_auditlog", kafkaTopic_auditlog);

                // 驗證並修改 NLog 設定
                NLogConfigurationLoader.Log_LoadEmbeddedConfig();

                var config = LogManager.Configuration;
                foreach (var target in config.AllTargets)
                {
                    if (target is Med3Core.Log.Common.Logging.KafkaTarget kafkaTarget)
                    {
                        kafkaTarget.BootstrapServers = kafkaBroker;
                        if (kafkaTarget.Name.EndsWith("_kafka") && kafkaTarget.Name.Contains("audit"))
                            kafkaTarget.Topic = kafkaTopic_auditlog;
                        else
                            kafkaTarget.Topic = kafkaTopic_aplog;
                    }
                }

                // 重新套用配置
                LogManager.ReconfigExistingLoggers();

                // 將 NLog 註冊
                builder.Logging.ClearProviders();
                builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
                builder.Host.UseNLog();

                // 註冊 ErrorMapper
                ErrorMapperFactory.RegisterAll(builder.Services);

                // OTEL / Jaeger / CORS
                var otlpEndpoint = Environment.GetEnvironmentVariable("OTLP_ENDPOINT") ?? throw new InvalidOperationException("Missing OTLP_ENDPOINT");
                var jaegerHost = Environment.GetEnvironmentVariable("JAEGER_HOST") ?? "localhost";
                var jaegerPort = int.Parse(Environment.GetEnvironmentVariable("JAEGER_PORT") ?? "6831");
                var OpenTelemetryResource = Environment.GetEnvironmentVariable("OPENTELEMENTRY_RESOURCE") ?? "IAMNC";
                var cors_Allowed_Origins = Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");

                var environment = Environment.GetEnvironmentVariable("ENV_TYPE") ?? "LOCAL";

                // 根據環境標誌設定多個 API 基礎網址（跟 IPAVC 相同概念）
                var apiBaseUrls = new Dictionary<string, string>
                {
                    { "ExternalKms", Environment.GetEnvironmentVariable("ExternalKms") ?? "https://kong-dp.apim:8443" },
                    { "ExternalGcatch", Environment.GetEnvironmentVariable("ExternalGcatch") ?? "https://med3apimddev.intra.nhi.gov.tw/dmpvj9501m01" }
                };
                builder.Services.AddSingleton(apiBaseUrls);

                foreach (var api in apiBaseUrls)
                {
                    builder.Services.AddHttpClient(api.Key, client =>
                    {
                        client.BaseAddress = new Uri(api.Value);
                    });
                }

                // 因為在本機開發時會有SSL問題，所以在開發環境要忽略SSL
                if (builder.Environment.IsDevelopment())
                {
                    builder.Services.AddHttpClient<TokenService>()
                        .ConfigurePrimaryHttpMessageHandler(() =>
                        {
                            return new HttpClientHandler
                            {
                                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
                            };
                        });

                    builder.Services.AddHttpClient<ApimService>(client =>
                    {
                        client.BaseAddress = new Uri(HttpKeys.APIM.GetBaseAddress());
                    })
                    .ConfigurePrimaryHttpMessageHandler(() =>
                    {
                        return new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
                        };
                    });

                    builder.Services.AddHttpClient("ExternalKms", client =>
                    {
                        client.BaseAddress = new Uri(apiBaseUrls["ExternalKms"]);
                    })
                    .ConfigurePrimaryHttpMessageHandler(() =>
                    {
                        return new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                        };
                    });

                    // 如果你 IAMNC 也需要序號 API，就跟 IPAVC 一樣開一個
                    builder.Services.AddHttpClient("SequenceAPI", client =>
                    {
                        client.BaseAddress = new Uri(HttpKeys.APIM.GetBaseAddress());
                    })
                    .ConfigurePrimaryHttpMessageHandler(() =>
                    {
                        return new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                        };
                    });
                }
                else
                {
                    builder.Services.AddHttpClient<TokenService>();
                    builder.Services.AddHttpClient("ExternalKms", client =>
                    {
                        client.BaseAddress = new Uri(apiBaseUrls["ExternalKms"]);
                    });
                    builder.Services.AddHttpClient<ApimService>(client =>
                    {
                        client.BaseAddress = new Uri(HttpKeys.APIM.GetBaseAddress());
                    });
                    builder.Services.AddHttpClient("SequenceAPI", client =>
                    {
                        client.BaseAddress = new Uri(HttpKeys.APIM.GetBaseAddress());
                    });
                }

                // Connection / Db 相關（跟 IPAVC 結構一致）
                builder.Services.AddSingleton<ConnectionSecrets>();
                builder.Services.AddHostedService<ConnectionService>();

                builder.Services.AddAuthorization();
                builder.Services.AddAuthentication();

                builder.Services.AddValidatorPipeline(typeof(Program).Assembly);

                // Keyed Token Request (用你 IAMNC 的環境變數名字)
                builder.Services.AddKeyedSingleton("APIM", new TokenRequestDto()
                {
                    grant_type = Environment.GetEnvironmentVariable("grant_type"),
                    scope = Environment.GetEnvironmentVariable("scope"),
                    client_id = Environment.GetEnvironmentVariable("client_id"),
                    client_secret = Environment.GetEnvironmentVariable("client_secret"),
                    keycloakUrl = Environment.GetEnvironmentVariable("KeycloakUrl"),
                });

                Console.WriteLine("======================== 取得APIM ========================");
               Console.WriteLine(@$" 取得APIM  grant_type={Environment.GetEnvironmentVariable("grant_type")}, scope={Environment.GetEnvironmentVariable("scope")}
, client_id={Environment.GetEnvironmentVariable("client_id")}, client_secret={Environment.GetEnvironmentVariable("client_secret")}, keycloakUrl={Environment.GetEnvironmentVariable("KeycloakUrl")}
");
                Console.WriteLine("======================== 取得APIM ========================");

                builder.Services.AddSingleton<TokenRequestDto>(sp =>
                {
                    return sp.GetRequiredKeyedService<TokenRequestDto>("APIM");
                });

                #region S3 檔案上傳下載相關設定
                if (builder.Environment.IsDevelopment())
                {
                    builder.Services.AddHttpClient<FileAccessManagerFactory>().ConfigurePrimaryHttpMessageHandler(() =>
                    {
                        return new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
                        };
                    });
                }
                else
                {
                    builder.Services.AddHttpClient<FileAccessManagerFactory>();
                }
                #endregion

                // Swagger
                Assembly assembly = Assembly.GetExecutingAssembly();
                builder.Services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "IAMNC API", Version = "v1" });
                    // 如果你有 ExampleFilters 類型，也可以跟 IPAVC 一樣加上 ExampleFilters()
                    // c.ExampleFilters();

                    var xmlFile = $"{assembly.GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    c.IncludeXmlComments(xmlPath);
                });
                // 如果 IAMNC 有 Example，可以比照 IPAVC
                // builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();

                // 透過 Keycloak 動態取得資料庫連線資訊
                builder.Services.AddSingleton<IDbTokenService, DbTokenService>();
                builder.Services.AddSingleton<ConnectionSecrets>();
                builder.Services.AddHostedService<ConnectionService>();

                // Cache / DbContext
                builder.Services.AddSingleton<IGCacheContext, GCacheContext>();
                builder.Services.AddSingleton<IOracleDbContext, OracleDbContext>();

                builder.Services.AddMemoryCache();

                // ====== Service / Repository 註冊（照你原本） ======

                // Service
                builder.Services.AddScoped<IIAMNC0003Service, IAMNC0003N01Service>();
                builder.Services.AddScoped<IIAMNC1010Service, IAMNC1010N01Service>();
                builder.Services.AddScoped<IIAMNC1020Service, IAMNC1020N01Service>();
                builder.Services.AddScoped<IIAMNC1030Service, IAMNC1030N01Service>();
                builder.Services.AddScoped<IIAMNC1031Service, IAMNC1031N01Service>();
                builder.Services.AddScoped<IIAMNC1040Service, IAMNC1040N01Service>();
                builder.Services.AddScoped<IIAMNC1050Service, IAMNC1050N01Service>();
                builder.Services.AddScoped<IIAMNC1060Service, IAMNC1060N01Service>();
                builder.Services.AddScoped<IIAMNC1070Service, IAMNC1070N01Service>();
                builder.Services.AddScoped<IIAMNC1080Service, IAMNC1080N01Service>();
                builder.Services.AddScoped<IIAMNC2010Service, IAMNC2010N01Service>();
                builder.Services.AddScoped<IIAMNC2020Service, IAMNC2020N01Service>();
                builder.Services.AddScoped<IIAMNC2030Service, IAMNC2030N01Service>();
                builder.Services.AddScoped<IIAMNC2031Service, IAMNC2031N01Service>();
                builder.Services.AddScoped<IIAMNC2040Service, IAMNC2040N01Service>();
                builder.Services.AddScoped<IIAMNC2050Service, IAMNC2050N01Service>();
                builder.Services.AddScoped<IIAMNC2060Service, IAMNC2060N01Service>();
                builder.Services.AddScoped<IIAMNC3000Service, IAMNC3000N01Service>();
                builder.Services.AddScoped<IIAMNC3001Service, IAMNC3001N01Service>();
                builder.Services.AddScoped<IIAMNC3010Service, IAMNC3010N01Service>();
                builder.Services.AddScoped<IIAMNC3020Service, IAMNC3020N01Service>();
                builder.Services.AddScoped<IIAMNC3030Service, IAMNC3030N01Service>();
                builder.Services.AddScoped<IIAMNC3031Service, IAMNC3031N01Service>();
                builder.Services.AddScoped<IIAMNC3040Service, IAMNC3040N01Service>();
                builder.Services.AddScoped<IIAMNC3050Service, IAMNC3050N01Service>();
                builder.Services.AddScoped<IIAMNC3060Service, IAMNC3060N01Service>();
                builder.Services.AddScoped<IIAMNC4010Service, IAMNC4010N01Service>();
                builder.Services.AddScoped<IIAMNC4020Service, IAMNC4020N01Service>();
                builder.Services.AddScoped<IIAMNC4030Service, IAMNC4030N01Service>();
                builder.Services.AddScoped<IIAMNCFlowLibService, IAMNCFlowLibService>();
                builder.Services.AddScoped<IIAMNCApplyFlowService, IAMNCApplyFlowService>();
                builder.Services.AddScoped<IIAMCommonService, IAMCommonService>();
                builder.Services.AddScoped<IMenuService, MenuService>();

                // Repository
                builder.Services.AddScoped<IIAMNC0003N01Repository, IAMNC0003N01Repository>();
                builder.Services.AddScoped<IIAMNC1010N01Repository, IAMNC1010N01Repository>();
                builder.Services.AddScoped<IIAMNC1020N01Repository, IAMNC1020N01Repository>();
                builder.Services.AddScoped<IIAMNC1030N01Repository, IAMNC1030N01Repository>();
                builder.Services.AddScoped<IIAMNC1031N01Repository, IAMNC1031N01Repository>();
                builder.Services.AddScoped<IIAMNC1040N01Repository, IAMNC1040N01Repository>();
                builder.Services.AddScoped<IIAMNC1050N01Repository, IAMNC1050N01Repository>();
                builder.Services.AddScoped<IIAMNC1060N01Repository, IAMNC1060N01Repository>();
                builder.Services.AddScoped<IIAMNC1070N01Repository, IAMNC1070N01Repository>();
                builder.Services.AddScoped<IIAMNC1080N01Repository, IAMNC1080N01Repository>();
                builder.Services.AddScoped<IIAMNC2010N01Repository, IAMNC2010N01Repository>();
                builder.Services.AddScoped<IIAMNC2020N01Repository, IAMNC2020N01Repository>();
                builder.Services.AddScoped<IIAMNC2030N01Repository, IAMNC2030N01Repository>();
                builder.Services.AddScoped<IIAMNC2031N01Repository, IAMNC2031N01Repository>();
                builder.Services.AddScoped<IIAMNC2040N01Repository, IAMNC2040N01Repository>();
                builder.Services.AddScoped<IIAMNC2050N01Repository, IAMNC2050N01Repository>();
                builder.Services.AddScoped<IIAMNC2060N01Repository, IAMNC2060N01Repository>();
                builder.Services.AddScoped<IIAMNC3000N01Repository, IAMNC3000N01Repository>();
                builder.Services.AddScoped<IIAMNC3001N01Repository, IAMNC3001N01Repository>();
                builder.Services.AddScoped<IIAMNC3010N01Repository, IAMNC3010N01Repository>();
                builder.Services.AddScoped<IIAMNC3020N01Repository, IAMNC3020N01Repository>();
                builder.Services.AddScoped<IIAMNC3030N01Repository, IAMNC3030N01Repository>();
                builder.Services.AddScoped<IIAMNC3031N01Repository, IAMNC3031N01Repository>();
                builder.Services.AddScoped<IIAMNC3040N01Repository, IAMNC3040N01Repository>();
                builder.Services.AddScoped<IIAMNC3050N01Repository, IAMNC3050N01Repository>();
                builder.Services.AddScoped<IIAMNC3060N01Repository, IAMNC3060N01Repository>();
                builder.Services.AddScoped<IIAMNC4010N01Repository, IAMNC4010N01Repository>();
                builder.Services.AddScoped<IIAMNC4020N01Repository, IAMNC4020N01Repository>();
                builder.Services.AddScoped<IIAMNC4030N01Repository, IAMNC4030N01Repository>();
                builder.Services.AddScoped<IIAMCommonRepository, IAMCommonRepository>();
                builder.Services.AddScoped<IIAMNCFlowLibRepository, IAMNCFlowLibRepository>();
                builder.Services.AddScoped<IIAMNCApplyFlowRepository, IAMNCApplyFlowRepository>();
                builder.Services.AddScoped<IMenuRepository, MenuRepository>();
                builder.Services.AddScoped<IRedisTokenRepository, RedisTokenRepository>();

                builder.Services.AddSingleton<RedisConfiguration>();
                builder.Services.AddSingleton<RedisConnectionManager>();

                // Helper
                builder.Services.AddScoped<IDateExtentions, DateExtentions>();
                builder.Services.AddScoped<IKmsRepository, KmsRepository>();
                builder.Services.AddScoped<IOracleTracingHelper, OracleTracingHelper>();
                builder.Services.AddScoped<IDictionaryToEntityHelper, DictionaryToEntityHelper>();
                builder.Services.AddScoped<IPxxtCodeRepository, PxxtCodeRepository>();
                builder.Services.AddScoped<IUserInfoServiceHelper, UserInfoServiceHelper>();
                builder.Services.AddScoped<IRedisTokenService, RedisTokenService>();

                // Controllers + ModelState 統一錯誤格式（比照 IPAVC）
                builder.Services.AddControllers()
                    .ConfigureApiBehaviorOptions(options =>
                    {
                        options.InvalidModelStateResponseFactory = context =>
                        {
                            var errors = context.ModelState
                                .Where(e => e.Value.Errors.Count > 0)
                                .Select(e =>
                                    e.Value.Errors.Select(x => x.ErrorMessage)
                                    .FirstOrDefault()
                                )
                                .FirstOrDefault();

                            var result = new ApiResponseVM<object>
                            {
                                Success = false,
                                Message = errors
                            };
                            return new BadRequestObjectResult(result);
                        };
                    });

                builder.Services.AddSwaggerGen(options =>
                {
                 
                    // 加入 XML 註解支援
                    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
                    if (File.Exists(xmlPath))
                    {
                        options.IncludeXmlComments(xmlPath);
                    }

                    // ✅ IFormFile 支援（讓 Swagger 顯示 Choose File 按鈕）
                    options.MapType<IFormFile>(() => new Microsoft.OpenApi.Models.OpenApiSchema
                    {
                        Type = "string",
                        Format = "binary"
                    });
                    // 定義 Bearer Token 安全性方案
                    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Description = "請輸入 JWT Token，直接輸入：{token}",
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT"
                    });
                    

                    // 全域要求使用 Bearer Token
                    options.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                      {
                         new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });


                });

                builder.Services.AddFluentValidation();
                builder.Services.AddEndpointsApiExplorer();

                builder.Services.AddSingleton<Logger>(_ => LogManager.GetCurrentClassLogger());

                // CORS：與 IPAVC 同一套 policy 名稱
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowSpecificOrigin", policy =>
                    {
                        if (builder.Environment.IsDevelopment())
                        {
                            policy.AllowAnyOrigin()
                                  .AllowAnyHeader()
                                  .AllowAnyMethod();
                        }
                        else
                        {
                            var defaultOrigins = new[] {
                                "http://localhost:3000",
                                "http://localhost:5051",
                                "https://localhost:7051"
                            };
                            var allowedOrigins = cors_Allowed_Origins?.Split(',')
                                                    ?? defaultOrigins;
                            policy.WithOrigins(allowedOrigins)
                                  .AllowAnyHeader()
                                  .AllowAnyMethod()
                                  .AllowCredentials();
                        }
                    });
                });


                /// <remarks>
                /// 註冊背景處理批次流程的服務 2026/8/14 Eric     
                /// 1.使用 BackgroundTaskQueue 來管理批次任務的佇列，
                /// 2.並由 BatchWorkerService 來處理這些任務。 
                /// 3.IMemoryCache 用於快取資料，提升效能。
                /// </remarks>
                // 1. 註冊 BackgroundTaskQueue 為 Singleton (全域唯一佇列)
                builder.Services.AddSingleton<BackgroundTaskQueue>();
                // 2. 註冊 BackgroundService
                builder.Services.AddHostedService<BatchWorkerService>();
                // 3. 註冊 IMemoryCache (Singleton)
                builder.Services.AddMemoryCache(); 

                var app = builder.Build();

                // 跟 IPAVC 一樣設 basePath，只是改成 iamncapi
                var basePath = "/iamncapi";
                app.UsePathBase(basePath);

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment() || EnvKey.EnableSwagger.GetEnvValue() == "TRUE")
                {
                    app.UseSwagger(options =>
                    {
                        options.RouteTemplate = "/swagger/{documentName}/swagger.json";
                        // 可選：設定 Swagger JSON 的前置路徑
                        options.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
                        {
                            var scheme = httpReq.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? httpReq.Scheme;
                            var host = httpReq.Headers["X-Forwarded-Host"].FirstOrDefault() ?? httpReq.Host.Value;
                            swaggerDoc.Servers = new List<OpenApiServer>
                            {
                                new OpenApiServer { Url = $"{scheme}://{host}{basePath}" }
                            };
                        });
                    });

                    app.UseSwaggerUI(options =>
                    {
                        options.RoutePrefix = "swagger";
                        options.SwaggerEndpoint($"{basePath}/swagger/v1/swagger.json", "IAMNC API v1");
                    });
                }
                //if (!app.Environment.IsDevelopment())
                //{
                //    app.UseHttpsRedirection();
                //}

                //app.UseMiddleware<TokenExpiryMiddleware>();
                app.UseAuthentication();
                app.UseAuthorization();

                // NLog Middleware + 統一錯誤處理
                app.UseMiddleware<NLogMdcMiddleware>();
                app.UseMiddleware<ValidationErrorLoggingMiddleware>();
                app.UseMiddleware<Err_GlobalExceptionMiddleware>();
                // 如果 IAMNC 有自己 ExceptionMiddleware，可以在這邊加

                app.UseCors("AllowSpecificOrigin");

                app.MapControllers();

                app.Run();

                static void EnsureDirectories(IConfiguration configuration)
                {
                    var templateDir = Environment.GetEnvironmentVariable("TemplateFileDirctory")
                                      ?? configuration["TemplateFileDirctory"]
                                      ?? "/app/Template";

                    if (!string.IsNullOrWhiteSpace(templateDir))
                    {
                        Directory.CreateDirectory(templateDir);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}








//using FluentValidation.AspNetCore;
//using Med3Core.Err.Common.Factories;
//using Med3Core.Err.Common.Middleware;
//using Med3Core.IAMNC.Business.EF.Helper;
//using Med3Core.IAMNC.Business.EF.Service;
//using Med3Core.IAMNC.Business.EF.Service.ReviewFlow;
//using Med3Core.IAMNC.Business.Interfaces;
//using Med3Core.IAMNC.Business.Models.Dtos;
//using Med3Core.IAMNC.Domain.Enums;
//using Med3Core.IAMNC.Infrastructure;
//using Med3Core.IAMNC.Infrastructure.Extensions;
//using Med3Core.IAMNC.Infrastructure.Helpers;
//using Med3Core.IAMNC.Infrastructure.Interface;
//using Med3Core.IAMNC.Repository;
//using Med3Core.IAMNC.Repository.Interfaces;
//using Med3Core.IAMNC.Repository.ReviewFlow;
//using Med3Core.IEACC1101.Common;
//using Med3Core.JTR.Common.Models.Dtos;
//using Med3Core.JTR.Common.Services;
//using Med3Core.Log.Common.Logging;
//using Med3Core.Log.Common.Middleware;
//using Med3Core.Oth.Common;
//using Med3Core.Oth.Common.Interfaces;
//using Med3Core.Val.Common.Extensions;
//using Microsoft.OpenApi.Models;
//using NLog;
//using NLog.Web;
//using System.Reflection;
//using static Med3Core.IAMNC.Domain.Enums.HttpKey;

//namespace Med3Core.IAMNC
//{
//    public class Program
//    {
//        private readonly static Logger _logger = LogManager.GetCurrentClassLogger();
//        /// <summary>
//        /// 程式進入點
//        /// </summary>
//        /// <param name="args">啟動參數</param>
//        public static void Main(string[] args)
//        {
//            try
//            {
//                // 啟動時輸出訊息，確保可以看到 log
//                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application starting...");
//                Console.WriteLine($"Environment: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");

//                // ----------------------------------------------------
//                // GDC 設定（保持不動）
//                // ----------------------------------------------------
//                GlobalDiagnosticsContext.Set("PodId", Environment.GetEnvironmentVariable("POD_NAME") ?? "nuknown");
//                GlobalDiagnosticsContext.Set("Namespace", Environment.GetEnvironmentVariable("POD_NAMESPACE") ?? "default");
//                GlobalDiagnosticsContext.Set("ContainerImage", Environment.GetEnvironmentVariable("CONTAINER_IMAGE") ?? "not-set");
//                GlobalDiagnosticsContext.Set("Machinename", Environment.GetEnvironmentVariable("NODE_NAME") ?? "nuknown");
//                GlobalDiagnosticsContext.Set("logDirectory", Environment.GetEnvironmentVariable("logDirectory") ?? "D:\\Logs");
//                GlobalDiagnosticsContext.Set("BusCode", Environment.GetEnvironmentVariable("BusCode") ?? "UnknewnBusCode");
//                GlobalDiagnosticsContext.Set("PgmId", Environment.GetEnvironmentVariable("PgmId") ?? "UnknewnPgmId");
//                GlobalDiagnosticsContext.Set("CaseSeqNo", Environment.GetEnvironmentVariable("CASE_SEQ_NO") ?? "UnkrewCaseSeqNo");

//                var builder = WebApplication.CreateBuilder(args);

//                Console.WriteLine("Loading embedded NLog config...");
//                NLogConfigurationLoader.Log_LoadEmbeddedConfig();
//                Console.WriteLine("NLog configuration loaded.");

//                // ----------------------------------------------------
//                // Kafka Target 設定（保持不動）
//                // ----------------------------------------------------
//                var kafkaBroker = Environment.GetEnvironmentVariable("kafkaBroker") ?? "192.168.242.59:9092";
//                GlobalDiagnosticsContext.Set("kafkaBroker", kafkaBroker);

//                var kafkaTopic_aplog = Environment.GetEnvironmentVariable("kafkaTopic_aplog") ?? "aplog";
//                GlobalDiagnosticsContext.Set("kafkaTopic_aplog", kafkaTopic_aplog);

//                var kafkaTopic_auditlog = Environment.GetEnvironmentVariable("kafkaTopic_auditlog") ?? "auditlog";
//                GlobalDiagnosticsContext.Set("kafkaTopic_auditlog", kafkaTopic_auditlog);

//                var config = LogManager.Configuration;
//                foreach (var target in config.AllTargets)
//                {
//                    if (target is KafkaTarget kafkaTarget)
//                    {
//                        kafkaTarget.BootstrapServers = kafkaBroker;

//                        if (kafkaTarget.Name.EndsWith("_kafka") && kafkaTarget.Name.Contains("audit"))
//                            kafkaTarget.Topic = kafkaTopic_auditlog;
//                        else
//                            kafkaTarget.Topic = kafkaTopic_aplog;
//                    }
//                }
//                LogManager.ReconfigExistingLoggers();
//                Console.WriteLine("NLog reconfigured.");

//                // 建立 NLog
//                builder.Logging.ClearProviders();
//                builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
//                builder.Logging.AddConsole();
//                builder.Host.UseNLog();
//                Console.WriteLine("NLog registered with DI container.");

//                // 根據環境標誌設定多個 API 基礎網址
//                //var apiBaseUrls = new Dictionary<string, string>
//                //{
//                //    { "ExternalKms", Environment.GetEnvironmentVariable("ExternalKms") ?? "http://encdec-deployment.encdec-service:8080/api/GetEncrypted" },
//                //    { "ExternalGcatch", Environment.GetEnvironmentVariable("ExternalGcatch") ?? "http://192.168.242.43:9010" }
//                //};
//                var apiBaseUrls = new Dictionary<string, string>
//                {
//                    { "ExternalKms", Environment.GetEnvironmentVariable("ExternalKms") ?? "https://kong-dp.apim:8443" },
//                    { "ExternalGcatch", Environment.GetEnvironmentVariable("ExternalGcatch") ?? "https://med3apimddev.intra.nhi.gov.tw/dmpvj9501m01" }
//                };

//                // 註冊 DI（保持不動）
//                builder.Services.AddSingleton<NLog.Logger>(provider => LogManager.GetCurrentClassLogger());

//                builder.Services.AddKeyedSingleton("APIM", new TokenRequestDto()
//                {
//                    grant_type = Environment.GetEnvironmentVariable("grant_type"),
//                    scope = Environment.GetEnvironmentVariable("KONG_SCOPE"),
//                    client_id = Environment.GetEnvironmentVariable("KONG_CLIENT"),
//                    client_secret = Environment.GetEnvironmentVariable("KONG_CLIENT_SECRET"),
//                    keycloakUrl = Environment.GetEnvironmentVariable("KeycloakUrl"),
//                });

//                // 只在開發環境或明確設定時才跳過 SSL 驗證
//                if (builder.Environment.IsDevelopment())
//                {
//                    builder.Services.AddHttpClient<TokenService>().ConfigurePrimaryHttpMessageHandler(() =>
//                    {
//                        return new HttpClientHandler
//                        {
//                            ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
//                        };
//                    });

//                    builder.Services.AddHttpClient<ApimService>(client =>
//                    {
//                        client.BaseAddress = new Uri(HttpKeys.APIM.GetBaseAddress());
//                    })
//                    .ConfigurePrimaryHttpMessageHandler(() =>
//                    {
//                        return new HttpClientHandler
//                        {
//                            ServerCertificateCustomValidationCallback = (message, cert, chain, SslPolicyErrors) => true
//                        };
//                    });

//                    builder.Services.AddHttpClient("ExternalKms", client =>
//                    {
//                        client.BaseAddress = new Uri(apiBaseUrls["ExternalKms"]);
//                    })
//                    .ConfigurePrimaryHttpMessageHandler(() =>
//                    {
//                        return new HttpClientHandler
//                        {
//                            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
//                        };
//                    });

//                    // 記錄警告
//                    builder.Services.AddLogging(logging =>
//                    {
//                        logging.AddConsole();
//                    });

//                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("SSL");
//                    logger.LogWarning("SSL certificate validation is disabled. This should only be used in development environments.");
//                }
//                else
//                {
//                    builder.Services.AddHttpClient<TokenService>();

//                    builder.Services.AddHttpClient("ExternalKms", client =>
//                    {
//                        client.BaseAddress = new Uri(apiBaseUrls["ExternalKms"]);
//                    });
//                    builder.Services.AddHttpClient<ApimService>(client =>
//                    {
//                        client.BaseAddress = new Uri(HttpKeys.APIM.GetBaseAddress());
//                    });
//                }

//                #region S3 檔案上傳下載相關設定(Med3Core.IEACC1101.Common)
//                if (builder.Environment.IsDevelopment())
//                {
//                    builder.Services.AddHttpClient<FileAccessManagerFactory>().ConfigurePrimaryHttpMessageHandler(() =>
//                    {
//                        return new HttpClientHandler
//                        {
//                            ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
//                        };
//                    });
//                }
//                else
//                {
//                    builder.Services.AddHttpClient<FileAccessManagerFactory>();
//                }
//                #endregion

//                builder.Services.AddAuthorization();
//                builder.Services.AddAuthentication();


//                //設定組態
//                var configuration = new ConfigurationBuilder()
//                    .AddEnvironmentVariables()
//                    .Build();


//                // 註冊
//                builder.Services.AddCors(options =>
//                {
//                    options.AddPolicy("AllowAny", policy =>
//                    {
//                        policy.SetIsOriginAllowed(origin => true)
//                              .AllowAnyMethod()
//                              .AllowAnyHeader()
//                              .AllowCredentials();
//                    });
//                });

//                //註冊 ErrorMapper
//                ErrorMapperFactory.RegisterAll(builder.Services);

//                var otlpEndpoint = Environment.GetEnvironmentVariable("OTLP_ENDPOINT") ?? throw new InvalidOperationException("Missing OTLP_ENDPOINT");
//                var jaegerHost = Environment.GetEnvironmentVariable("JAEGER_HOST") ?? "localhost";
//                var jaegerPort = int.Parse(Environment.GetEnvironmentVariable("JAEGER_PORT") ?? "6831");
//                var OpenTelemetryResource = Environment.GetEnvironmentVariable("OPENTELEMETRY_RESOURCE") ?? "NhiCore.PxxCode.Service";
//                var cors_Allowed_Origins = Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");

//                var environment = Environment.GetEnvironmentVariable("ENV_TYPE") ?? "LOCAL";
//                // 根據環境標誌設定多個 API 基礎網址
//                //var apiBaseUrls = new Dictionary<string, string>
//                //{
//                //    { "ExternalKms", Environment.GetEnvironmentVariable("ExternalKms") ?? "http://encdec-deployment.encdec-service:8080/api/GetEncrypted" },
//                //    { "ExternalGcatch", Environment.GetEnvironmentVariable("ExternalGcatch") ?? "http://192.168.242.43:9010" }
//                //};
//                // 將 API 基礎網址注入到 DI 容器中
//                builder.Services.AddSingleton(apiBaseUrls);
//                // 註冊 HttpClient 並根據 API 名稱設定 BaseAddress
//                foreach (var api in apiBaseUrls)
//                {
//                    builder.Services.AddHttpClient(api.Key, client =>
//                    {
//                        client.BaseAddress = new Uri(api.Value);
//                    });
//                }

//                builder.Services.AddHttpClient("APIM", client =>
//                {
//                    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("APIM_URL"));

//                }).ConfigurePrimaryHttpMessageHandler(() =>
//                {
//                    return new HttpClientHandler
//                    {
//                        ServerCertificateCustomValidationCallback = (message, cert, chain, SslPolicyErrors) => true
//                    };
//                });




//                builder.Services.AddValidatorPipeline(typeof(Program).Assembly);

//                Assembly assembly = Assembly.GetExecutingAssembly();
//                builder.Services.AddSwaggerGen(c =>
//                {
//                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "IAMNC API", Version = "v1" });
//                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//                    {
//                        Description = "應用系統權限管控子系統\r\n",
//                        Name = "Authorization",
//                        In = ParameterLocation.Header,
//                        Type = SecuritySchemeType.Http,
//                        Scheme = "bearer",
//                        BearerFormat = "JWT"
//                    });
//                    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
//                        {
//                            new OpenApiSecurityScheme {
//                                Reference = new OpenApiReference {
//                                    Type = ReferenceType.SecurityScheme,
//                                    Id = "Bearer"
//                                }
//                            },
//                            new string[] {}
//                        }
//                    });

//                    var xmlFile = $"{assembly.GetName().Name}.xml";
//                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//                    c.IncludeXmlComments(xmlPath);
//                });

//                builder.Services.AddScoped<IGCacheContext, GCacheContext>();
//                builder.Services.AddSingleton<IOracleDbContext, OracleDbContext>();
//                builder.Services.AddSingleton<ConnectionSecrets>();
//                builder.Services.AddHostedService<ConnectionService>();
//                builder.Services.AddMemoryCache();
//                // Service

//                builder.Services.AddScoped<IIAMNC1010Service, IAMNC1010N01Service>();
//                builder.Services.AddScoped<IIAMNC1020Service, IAMNC1020N01Service>();
//                builder.Services.AddScoped<IIAMNC1030Service, IAMNC1030N01Service>();
//                builder.Services.AddScoped<IIAMNC1031Service, IAMNC1031N01Service>();
//                builder.Services.AddScoped<IIAMNC1040Service, IAMNC1040N01Service>();
//                builder.Services.AddScoped<IIAMNC1050Service, IAMNC1050N01Service>();
//                builder.Services.AddScoped<IIAMNC2010Service, IAMNC2010N01Service>();
//                builder.Services.AddScoped<IIAMNC2020Service, IAMNC2020N01Service>();
//                builder.Services.AddScoped<IIAMNC2030Service, IAMNC2030N01Service>();
//                builder.Services.AddScoped<IIAMNC2040Service, IAMNC2040N01Service>();
//                builder.Services.AddScoped<IIAMNC2050Service, IAMNC2050N01Service>();
//                builder.Services.AddScoped<IIAMNC2060Service, IAMNC2060N01Service>();
//                builder.Services.AddScoped<IIAMNC3000Service, IAMNC3000N01Service>();
//                builder.Services.AddScoped<IIAMNC3001Service, IAMNC3001N01Service>();
//                builder.Services.AddScoped<IIAMNC3020Service, IAMNC3020N01Service>();
//                builder.Services.AddScoped<IIAMNC3030Service, IAMNC3030N01Service>();
//                builder.Services.AddScoped<IIAMNC3040Service, IAMNC3040N01Service>();
//                builder.Services.AddScoped<IIAMNC3050Service, IAMNC3050N01Service>();
//                builder.Services.AddScoped<IIAMNC3060Service, IAMNC3060N01Service>();
//                builder.Services.AddScoped<IIAMNC4010Service, IAMNC4010N01Service>();
//                builder.Services.AddScoped<IIAMNC4020Service, IAMNC4020N01Service>();
//                builder.Services.AddScoped<IIAMNC4030Service, IAMNC4030N01Service>();
//                builder.Services.AddScoped<IIAMNCFlowLibService, IAMNCFlowLibService>();
//                builder.Services.AddScoped<IIAMCommonService, IAMCommonService>();
//                builder.Services.AddScoped<IMenuService, MenuService>();  // 選單服務

//                // Repository
//                builder.Services.AddScoped<IIAMNC1010N01Repository, IAMNC1010N01Repository>();
//                builder.Services.AddScoped<IIAMNC1020N01Repository, IAMNC1020N01Repository>();
//                builder.Services.AddScoped<IIAMNC1030N01Repository, IAMNC1030N01Repository>();
//                builder.Services.AddScoped<IIAMNC1031N01Repository, IAMNC1031N01Repository>();
//                builder.Services.AddScoped<IIAMNC1040N01Repository, IAMNC1040N01Repository>();
//                builder.Services.AddScoped<IIAMNC1050N01Repository, IAMNC1050N01Repository>();
//                builder.Services.AddScoped<IIAMNC2010N01Repository, IAMNC2010N01Repository>();
//                builder.Services.AddScoped<IIAMNC2020N01Repository, IAMNC2020N01Repository>();
//                builder.Services.AddScoped<IIAMNC2030N01Repository, IAMNC2030N01Repository>();
//                builder.Services.AddScoped<IIAMNC2040N01Repository, IAMNC2040N01Repository>();
//                builder.Services.AddScoped<IIAMNC2050N01Repository, IAMNC2050N01Repository>();
//                builder.Services.AddScoped<IIAMNC2060N01Repository, IAMNC2060N01Repository>();
//                builder.Services.AddScoped<IIAMNC3000N01Repository, IAMNC3000N01Repository>();
//                builder.Services.AddScoped<IIAMNC3001N01Repository, IAMNC3001N01Repository>();
//                builder.Services.AddScoped<IIAMNC3020N01Repository, IAMNC3020N01Repository>();
//                builder.Services.AddScoped<IIAMNC3030N01Repository, IAMNC3030N01Repository>();
//                builder.Services.AddScoped<IIAMNC3040N01Repository, IAMNC3040N01Repository>();
//                builder.Services.AddScoped<IIAMNC3050N01Repository, IAMNC3050N01Repository>();
//                builder.Services.AddScoped<IIAMNC3060N01Repository, IAMNC3060N01Repository>();
//                builder.Services.AddScoped<IIAMNC4010N01Repository, IAMNC4010N01Repository>();
//                builder.Services.AddScoped<IIAMNC4020N01Repository, IAMNC4020N01Repository>();
//                builder.Services.AddScoped<IIAMNC4030N01Repository, IAMNC4030N01Repository>();
//                builder.Services.AddScoped<IIAMCommonRepository, IAMCommonRepository>();
//                builder.Services.AddScoped<IIAMNCFlowLibRepository, IAMNCFlowLibRepository>();
//                builder.Services.AddScoped<IMenuRepository, MenuRepository>();  // 選單 Repository

//                // Helper
//                builder.Services.AddScoped<IDateExtentions, DateExtentions>();
//                builder.Services.AddScoped<IKmsRepository, KmsRepository>();
//                builder.Services.AddScoped<IOracleTracingHelper, OracleTracingHelper>();
//                builder.Services.AddScoped<IDictionaryToEntityHelper, DictionaryToEntityHelper>();
//                builder.Services.AddScoped<IPxxtCodeRepository, PxxtCodeRepository>();
//                builder.Services.AddScoped<IUserInfoServiceHelper, UserInfoServiceHelper>();

//                // 檔案下載註冊
//                builder.Services.AddHttpClient<FileAccessManagerFactory>(client =>
//                {
//                    client.Timeout = Timeout.InfiniteTimeSpan;
//                })
//                .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
//                {
//                    MaxConnectionsPerServer = 64,
//                    PooledConnectionLifetime = TimeSpan.FromMinutes(3),
//                    PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
//                    KeepAlivePingDelay = TimeSpan.FromSeconds(30),
//                    KeepAlivePingTimeout = TimeSpan.FromSeconds(15),
//                    KeepAlivePingPolicy = HttpKeepAlivePingPolicy.Always
//                });

//                builder.SetKafkaAndNLog();
//                builder.SetTokenService();
//                builder.SetApimHttpClient();

//                builder.Services.AddControllers();
//                builder.Services.AddFluentValidation();
//                builder.Services.AddEndpointsApiExplorer();

//                builder.Services.AddRouting(options =>
//                {
//                    options.LowercaseUrls = true;
//                });

//                var app = builder.Build();

//                // ----------------------------------------------------
//                // ⭐ 正確的 Middleware pipeline
//                // ----------------------------------------------------

//                app.UseRouting();

//                if (app.Environment.IsDevelopment() || EnvKey.EnableSwagger.GetEnvValue() == "TRUE")
//                {
//                    app.UseSwagger(options =>
//                        options.RouteTemplate = "/iamncapi/swagger/{documentName}/swagger.json");

//                    app.UseSwaggerUI(options =>
//                    {
//                        options.RoutePrefix = "iamncapi/swagger";
//                        options.SwaggerEndpoint("/iamncapi/swagger/v1/swagger.json", "iamncapi");
//                    });
//                }

//                // CORS 必須在 routing 之後
//                app.UseCors("AllowAny");

//                app.UseAuthentication();
//                app.UseAuthorization();
//                app.UseMiddleware<ValidationErrorLoggingMiddleware>();

//                // ----------------------------------------------------
//                // 統一錯誤處理（兩層）
//                // ----------------------------------------------------

//                // 第一層：統一格式的錯誤輸出（Err_GlobalExceptionMiddleware）
//                app.UseMiddleware<Err_GlobalExceptionMiddleware>();

//                // 第二層：全域未處理例外（handler）
//                app.Use(async (context, next) =>
//                {
//                    try
//                    {
//                        await next();
//                    }
//                    catch (Exception ex)
//                    {
//                        _logger.Error(ex.ToString(),
//                            $"Unhandled exception caught in global middleware handler path:{context.Request.Path}");
//                        throw;
//                    }
//                });

//                app.UseHttpsRedirection();

//                // NLog MDC 必須放在比較前面
//                app.UseMiddleware<NLogMdcMiddleware>();
//                app.MapControllers();

//                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application started successfully!");
//                Console.WriteLine($"Listening on: {Environment.GetEnvironmentVariable("ASPNETCORE_URLS")}");

//                app.Run();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] FATAL ERROR during startup:");
//                Console.WriteLine(ex.ToString());
//                _logger?.Error(ex, "Application terminated unexpectedly");
//                throw;
//            }
//            finally
//            {
//                LogManager.Shutdown();
//            }
//        }
//    }
//}