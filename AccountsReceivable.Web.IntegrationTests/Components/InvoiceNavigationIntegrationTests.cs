using System.Net;

namespace AccountsReceivable.Web.IntegrationTests.Components;

public class InvoiceNavigationIntegrationTests : TestBase
{
    [Fact]
    public async Task InvoiceNavigation_ReturnsSuccessStatusCode()
    {
        var response = await Client.GetAsync("/Navigation/InvoiceList");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task InvoiceNavigation_ContainsExpectedContent()
    {
        var response = await Client.GetAsync("/Navigation/InvoiceList");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("CircleCi", content);
    }
}