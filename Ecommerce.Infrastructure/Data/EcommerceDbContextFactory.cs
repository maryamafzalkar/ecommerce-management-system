
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Ecommerce.Infrastructure.Data;

public class EcommerceDbContextFactory
    : IDesignTimeDbContextFactory<EcommerceDbContext>
{
    public EcommerceDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddUserSecrets("3e8eca1c-7651-4182-bcf0-9e07d6bc0740")
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is missing.");
        }

        var optionsBuilder =
            new DbContextOptionsBuilder<EcommerceDbContext>();

        optionsBuilder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(
                "Ecommerce.Infrastructure"));

        return new EcommerceDbContext(optionsBuilder.Options);
    }
}
