using Microsoft.Extensions.Configuration;
using Npgsql;

namespace CSLib.Database
{
    public class ConnectionString
    {
        public static string Get(IConfiguration configuration)
        {
            bool onTheDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

            if (onTheDocker)
            {
                return CreateString(configuration);
            }

            string? connectionString = configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                return connectionString;
            }

            throw new InvalidOperationException(
                "Database connection is not configured. Set ConnectionStrings:DefaultConnection or the DB_* environment variables.");
        }

        private static string CreateString(IConfiguration configuration)
        {
            string Required(string key)
            {
                string? value = configuration[key];
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException($"Database environment setting '{key}' is missing.");
                }
                return value;
            }

            return new NpgsqlConnectionStringBuilder
            {
                Host = Required("DB_HOST"),
                Port = int.Parse(Required("DB_PORT")),
                Username = Required("DB_USER"),
                Password = Required("DB_PASSWORD"),
                Database = Required("DB_NAME")
            }.ConnectionString;
        }
    }
}