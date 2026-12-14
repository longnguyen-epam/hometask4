using LiteDB;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CartService.Tests.Integration
{
    // Runs the real Cart API in memory, with LiteDB kept in memory instead of a file.
    public sealed class CartApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureTestServices(services =>
                services.AddSingleton<ILiteDatabase>(new LiteDatabase(new MemoryStream())));
    }
}
