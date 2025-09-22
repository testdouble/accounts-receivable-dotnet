using System.Net;

namespace AccountsReceivable.Web.IntegrationTests.Pages;

public class PreferencesPageIntegrationTests : TestBase
{
    [Fact]
    public async Task PreferencesPage_ReturnsSuccessStatusCode()
    {
        var response = await Client.GetAsync("/Preferences");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PreferencesPage_ContainsExpectedContent()
    {
        var response = await Client.GetAsync("/Preferences");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("value=\"USD\" selected", content);
    }

    [Fact]
    public async Task PreferencesPage_CanSwitchCurrency()
    {
        var updateResponse = await Client.PostAsync(
            "/Preferences/SaveCurrency",
            new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["currency"] = "EUR"
                }
            )
        );
        Assert.True(updateResponse.IsSuccessStatusCode);

        var response = await Client.GetAsync("/Preferences");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("value=\"EUR\" selected", content);
    }
}