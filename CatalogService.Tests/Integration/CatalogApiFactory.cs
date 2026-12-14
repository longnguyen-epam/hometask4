using CatalogService.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogService.Tests.Integration
{
    // Runs the real Catalog API in memory against a throw-away SQL Server LocalDB database.
    public sealed class CatalogApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly string _connectionString =
            $@"Server=(localdb)\MSSQLLocalDB;Database=CatalogApiTests_{Guid.NewGuid():N};Trusted_Connection=True;TrustServerCertificate=True";

        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.UseSetting("ConnectionStrings:Catalog", _connectionString);

        public Task InitializeAsync() => Task.CompletedTask;

        async Task IAsyncLifetime.DisposeAsync()
        {
            using (var scope = Services.CreateScope())
                await scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.EnsureDeletedAsync();

            await DisposeAsync();
        }
    }
}
