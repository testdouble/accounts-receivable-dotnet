using AccountsReceivable.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AccountsReceivable.Web.IntegrationTests;

public class IntegrationTestsApplicationFactory : WebApplicationFactory<Program>
{

    private readonly Guid UniqueId = Guid.NewGuid();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.ConfigureDbContext<AppDbContext>(
                options => options.UseInMemoryDatabase($"AccountsReceivableIntegrationTests_{UniqueId}"));
        });
    }
}