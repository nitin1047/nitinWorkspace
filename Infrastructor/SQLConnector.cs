using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructor
{
    public interface IDatabaseFactory
    {
        DbConnection CreateConnection(string connectionString);
        DbCommand CreateCommand(string sql, DbConnection connection);
        DbParameter CreateParameter(string name, object? value);
    }

    public sealed class SqlServerDatabaseFactory : IDatabaseFactory
    {
        public DbConnection CreateConnection(string connectionString)
            => new SqlConnection(connectionString);

        public DbCommand CreateCommand(string sql, DbConnection connection)
            => new SqlCommand(sql, (SqlConnection)connection);

        public DbParameter CreateParameter(string name, object? value)
            => new SqlParameter(name, value ?? DBNull.Value);
    }

    public sealed class PostgresDatabaseFactory : IDatabaseFactory
    {
        public DbConnection CreateConnection(string connectionString)
            => new NpgsqlConnection(connectionString);

        public DbCommand CreateCommand(string sql, DbConnection connection)
            => new NpgsqlCommand(sql, (NpgsqlConnection)connection);

        public DbParameter CreateParameter(string name, object? value)
            => new NpgsqlParameter(name, value ?? DBNull.Value);
    }

}
