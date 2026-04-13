using System;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Scool_Tech.Infrastructure;

public class AppEnvironment(IConfiguration configuration)
{
    public string ConnectionString
    {
        get
        {
            var rawConnectionString = configuration.GetConnectionString("PostgreSql")
                                      ?? "Host=localhost;Port=5432;Database=school_room_management;Username=postgres;Password=postgres";
            var builder = new NpgsqlConnectionStringBuilder(rawConnectionString)
            {
                CancellationTimeout = 3
            };

            builder.Timeout = builder.Timeout > 0 ? Math.Min(builder.Timeout, 5) : 5;
            builder.CommandTimeout = builder.CommandTimeout > 0 ? Math.Min(builder.CommandTimeout, 10) : 10;

            return builder.ConnectionString;
        }
    }

    public string SchoolName => configuration["Application:SchoolName"] ?? "РњР‘РћРЈ РЎРћРЁ в„– 2";
}
