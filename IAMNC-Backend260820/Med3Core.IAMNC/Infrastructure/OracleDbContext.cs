using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.Oth.Common.Interfaces;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Med3Core.IAMNC.Infrastructure
{
    public class OracleDbContext : IOracleDbContext
    {
        private readonly string _connectionString;
        private readonly ILogger<OracleDbContext> _logger;

        public OracleDbContext(IConfiguration config, ConnectionSecrets secrets, ILogger<OracleDbContext> logger)
        {
            _logger = logger;
            //_connectionString = EnvKey.OracleConnString.GetEnvValue() ?? throw new NullReferenceException("未獲取 Oracle 連線字串");
            _connectionString = secrets.Oracle3ConnectionSecret ?? throw new InvalidOperationException("OracleDb connection string is missing in configuration.");
        }

        public IDbConnection CreateConnection()
        {
            return new OracleConnection(_connectionString);
        }
    }
}