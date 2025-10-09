using System.Net;

namespace AccountsReceivable.Web.IntegrationTests.Pages;

public class HomePageIntegrationTests : TestBase
{
    [Fact]
    public async Task HomePage_ReturnsSuccessStatusCode()
    {
        var response = await Client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task HomePage_ContainsExpectedContent()
    {
        var response = await Client.GetAsync("/");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("Accounts Receivable", content);
    }
}