using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Scool_Tech.Data;

namespace Scool_Tech.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<SchoolDbContext>();
        await context.Database.EnsureCreatedAsync().ConfigureAwait(false);

        var scriptPath = Path.Combine(AppContext.BaseDirectory, "Database", "school_audit_schema.sql");
        if (!File.Exists(scriptPath))
        {
            return;
        }

        var sql = await File.ReadAllTextAsync(scriptPath).ConfigureAwait(false);
        await context.Database.ExecuteSqlRawAsync(sql).ConfigureAwait(false);
    }
}
