using Infrastructor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructor
{
    public class LogNLBigINTRepo
    {
        private readonly IDatabaseFactory _databaseFactory;
        private readonly string _connectionString;  

        public LogNLBigINTRepo(IDatabaseFactory databaseFactory, string connectionString) 
        {
            _databaseFactory = databaseFactory;
            _connectionString = connectionString;   
        }

        public long GetOrderIdByLogId(long logId)
        {
            using var connection = _databaseFactory.CreateConnection(_connectionString);
            connection.Open();
            string sql = "SELECT * FROM LogNLBigINT WHERE LogId = @LogId";
            using var command = _databaseFactory.CreateCommand(sql, connection);
            command.Parameters.Add(_databaseFactory.CreateParameter("@LogId", logId));
            var result = command.ExecuteScalar();
            return result != null ? (long)result : 0;
        }
    }
}
