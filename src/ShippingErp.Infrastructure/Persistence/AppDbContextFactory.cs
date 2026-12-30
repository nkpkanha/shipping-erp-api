using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ShippingErp.Infrastructure.Persistence;

/// <summary>
/// Design-time factory so the EF Core tools (<c>dotnet ef migrations add</c>, etc.) can
/// create the context without running the API host. The connection string can be
/// overridden with the SHIPPINGERP_DESIGN_CONNECTION environment variable.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("SHIPPINGERP_DESIGN_CONNECTION")
            ?? "Server=localhost;Database=ShippingErp;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(AppDbContextFactory).Assembly.FullName))
            .Options;

        return new AppDbContext(options);
    }
}
