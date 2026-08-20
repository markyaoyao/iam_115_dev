using Med3Core.Oth.Common.Interfaces;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Med3Core.IAMNC.Infrastructure.Helpers
{
    public class OracleHelper(IOracleDbContext oracleDbContext)
    {
        /// <summary>
        /// 執行SELECT語法
        /// </summary>
        /// <param name="sql">SQL語法</param>
        /// <param name="action">查詢完後要執行的動作</param>
        /// <param name="parameters">參數話查詢需要Oracle參數</param>
        /// <returns></returns>
        public async Task RunSelectSql(string sql, Action<OracleDataReader> action, params OracleParameter[] parameters)
        {
            using var connection = (OracleConnection)oracleDbContext.CreateConnection();

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }

            using OracleCommand command = connection.CreateCommand();

            command.Parameters.AddRange(parameters);
            command.CommandText = sql;

            using OracleDataReader reader = await command.ExecuteReaderAsync();
            reader.FetchSize = reader.RowSize * 20000;
            while (reader.Read())
            {
                if (reader.HasRows)
                {
                    action(reader);
                }
            }
        }
    }
}