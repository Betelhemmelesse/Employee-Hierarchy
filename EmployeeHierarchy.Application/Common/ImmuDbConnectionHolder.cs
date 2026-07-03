using System;
using System.Threading.Tasks;
using ImmuDB;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EmployeeHierarchy.Application.Common
{
    /// <summary>
    /// Holds a singleton immudb client opened at startup. Returns null when connection fails
    /// so the API can still serve requests (Postgres-only audit trail).
    /// </summary>
    public class ImmuDbConnectionHolder
    {
        public ImmuClient? Client { get; private set; }

        public async Task ConnectAsync(IConfiguration configuration, ILogger logger)
        {
            var section = configuration.GetSection("ImmuDb");
            var host = section["Host"] ?? "localhost";
            var port = int.TryParse(section["Port"], out var p) ? p : 3322;
            var username = section["Username"] ?? "immudb";
            var password = section["Password"] ?? "immudb";
            var database = section["Database"] ?? "defaultdb";

            try
            {
                var client = ImmuClient.NewBuilder()
                    .WithServerUrl(host)
                    .WithServerPort(port)
                    .Build();

                await client.Open(username, password, database);
                Client = client;
                logger.LogInformation("Connected to immudb at {Host}:{Port}, database {Database}.", host, port, database);
            }
            catch (Exception ex)
            {
                Client = null;
                logger.LogError(ex,
                    "Failed to connect to immudb at {Host}:{Port}. Activity logs will be written to Postgres only; tamper verification will be unavailable until immudb is reachable.",
                    host, port);
            }
        }
    }
}
