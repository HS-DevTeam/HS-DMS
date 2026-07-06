using DMS.Api;
using DMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Tests.Integration;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private static readonly string _testDbPath = Path.Combine(
        Path.GetTempPath(),
        $"test_{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<DmsDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<DmsDbContext>(options =>
            {
                options.UseSqlite(
                    $"Data Source={_testDbPath}",
                    sqliteOptions => sqliteOptions.MigrationsAssembly("DMS.Infrastructure")
                );
            });
        });

        builder.UseEnvironment("Test");
    }

    public void InitializeDatabase()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DmsDbContext>();
        
        // Create database and apply migrations
        dbContext.Database.EnsureDeleted();
        dbContext.Database.Migrate();
        
        // Seed test data
        SeedTestData(dbContext);
    }

    private void SeedTestData(DmsDbContext dbContext)
    {
        if (!dbContext.DocumentTypes.Any())
        {
            var tenantId = Guid.NewGuid();
            var documentType = new DMS.Domain.Entities.DocumentType
            {
                Id = Guid.NewGuid(),
                Name = "Test Document Type",
                MinimumConfidence = 0.8m,
                TenantId = tenantId
            };

            dbContext.DocumentTypes.Add(documentType);
            dbContext.SaveChanges();
        }
    }

    public override async ValueTask DisposeAsync()
    {
        if (File.Exists(_testDbPath))
        {
            File.Delete(_testDbPath);
        }
        await base.DisposeAsync();
    }
}
