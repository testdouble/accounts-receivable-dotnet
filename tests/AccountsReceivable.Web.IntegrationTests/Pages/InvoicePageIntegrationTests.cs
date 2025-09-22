using System.Net;

namespace AccountsReceivable.Web.IntegrationTests.Pages;

public class InvoicePageIntegrationTests : TestBase
{
    [Fact]
    public async Task InvoicePage_ReturnsSuccessStatusCode()
    {
        var response = await Client.GetAsync("/Invoice/Details/4090510f-9db0-46e0-aeb7-1586e8bfa3fa");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task InvoicePage_ContainsExpectedContent()
    {
        var response = await Client.GetAsync("/Invoice/Details/4090510f-9db0-46e0-aeb7-1586e8bfa3fa");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("CircleCi", content);
    }

    [Fact]
    public async Task InvoiceCreationPage_ReturnsSuccessStatusCode()
    {
        var response = await Client.GetAsync("/Invoice/New");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}