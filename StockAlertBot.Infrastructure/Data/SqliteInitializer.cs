using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace StockAlertBot.Infrastructure.Data
{
    public class SqliteInitializer
    {
        public static void EnableWal(string connectionString, ILogger logger)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                PRAGMA journal_mode=WAL;
                PRAGMA synchronous=NORMAL;
                PRAGMA temp_store=MEMORY;
            ";

            command.ExecuteNonQuery();
            logger.LogInformation("SQLite WAL mode enabled");
        }
    }
}