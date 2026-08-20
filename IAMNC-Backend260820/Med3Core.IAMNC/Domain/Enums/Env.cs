using Med3Core.IAMNC.Infrastructure.Extensions;
using System.ComponentModel;

namespace Med3Core.IAMNC.Domain.Enums
{
    public static class Env
    {
        public static string? GetEnvValue(this EnvKey key) => Environment.GetEnvironmentVariable(key.GetDescription());
    }

    public enum EnvKey
    {
        /// <summary>
        /// Oracle連線字串
        /// </summary>
        [Description("ORACLE_CONNECTION")]
        OracleConnString,
        /// <summary>
        /// 程式代號
        /// </summary>
        [Description("POD_NAMESPACE")]
        PodNamespace,
        [Description("CONTAINER_IMAGE")]
        ContainerImage,
        /// <summary>
        /// 程式代號
        /// </summary>
        [Description("PGM_ID")]
        PgmId,
        /// <summary>
        /// 
        /// </summary>
        [Description("OPENTELEMENTRY_RESOURCE")]
        OpentelementryResource,
        /// <summary>
        /// 
        /// </summary>
        [Description("OPENTELEMENTRY_SERVERNAME")]
        OpentelementryServername,
        /// <summary>
        /// 
        /// </summary>
        [Description("OTLP_ENDPOINT")]
        OtlpEndpoint,
        /// <summary>
        /// 
        /// </summary>
        [Description("METER_MONGO")]
        MeterMongo,
        /// <summary>
        /// 
        /// </summary>
        [Description("JAEGER_HOST")]
        JaegerHost,
        /// <summary>
        /// 
        /// </summary>
        [Description("JAEGER_PORT")]
        JaegerPort,
        /// <summary>
        /// Log資料夾
        /// </summary>
        [Description("logDirectory")]
        LogDirectory,
        /// <summary>
        /// 程式代號前五碼
        /// </summary>
        [Description("BUS_CODE")]
        BusCode,
        /// <summary>
        /// 檔案目錄
        /// </summary>
        [Description("FileDirctory")]
        FileDirctory,
        /// <summary>
        /// 允許顯示Swagger
        /// </summary>
        [Description("ENABLE_SWAGGER")]
        EnableSwagger
    }
}