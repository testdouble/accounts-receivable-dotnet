using Microsoft.AspNetCore.Mvc.Testing;

namespace AccountsReceivable.Web.IntegrationTests;

public abstract class TestBase : IDisposable
{
    protected readonly IntegrationTestsApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected TestBase()
    {
        Factory = new IntegrationTestsApplicationFactory();

    

        Client = Factory.CreateClient();
    }

    public virtual void Dispose()
    {
        Client?.Dispose();
        Factory?.Dispose();
        GC.SuppressFinalize(this);
    }
}