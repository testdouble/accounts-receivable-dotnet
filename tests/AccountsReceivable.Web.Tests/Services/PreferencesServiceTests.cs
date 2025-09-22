using AccountsReceivable.Core.Entities;
using AccountsReceivable.Web.Services;
using Microsoft.AspNetCore.Http;
using Moq;

namespace AccountsReceivable.Web.Tests.Services;

public class PreferencesServiceTests
{
    private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
    private readonly Mock<HttpContext> _mockHttpContext;
    private readonly Mock<HttpRequest> _mockRequest;
    private readonly Mock<HttpResponse> _mockResponse;
    private readonly Mock<IRequestCookieCollection> _mockRequestCookies;
    private readonly Mock<IResponseCookies> _mockResponseCookies;
    private readonly PreferencesService _preferencesService;

    public PreferencesServiceTests()
    {
        _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        _mockHttpContext = new Mock<HttpContext>();
        _mockRequest = new Mock<HttpRequest>();
        _mockResponse = new Mock<HttpResponse>();
        _mockRequestCookies = new Mock<IRequestCookieCollection>();
        _mockResponseCookies = new Mock<IResponseCookies>();

        _mockHttpContext.Setup(c => c.Request).Returns(_mockRequest.Object);
        _mockHttpContext.Setup(c => c.Response).Returns(_mockResponse.Object);
        _mockRequest.Setup(r => r.Cookies).Returns(_mockRequestCookies.Object);
        _mockResponse.Setup(r => r.Cookies).Returns(_mockResponseCookies.Object);
        _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(_mockHttpContext.Object);

        _preferencesService = new PreferencesService(_mockHttpContextAccessor.Object);
    }

    [Fact]
    public void GetPreferences_ReturnsDefaultPreferences_WhenNoCurrencyCookieExists()
    {
        _mockRequestCookies.Setup(c => c.ContainsKey("currency")).Returns(false);

        var result = _preferencesService.GetPreferences();

        Assert.NotNull(result);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void GetPreferences_ReturnsCurrencyFromCookie_WhenCurrencyCookieExists()
    {
        _mockRequestCookies.Setup(c => c.ContainsKey("currency")).Returns(true);
        _mockRequestCookies.Setup(c => c["currency"]).Returns("EUR");

        var result = _preferencesService.GetPreferences();

        Assert.NotNull(result);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void GetPreferences_ThrowsException_WhenHttpContextIsNull()
    {
        _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns((HttpContext?)null);

        var exception = Assert.Throws<Exception>(() => _preferencesService.GetPreferences());
        Assert.Equal("The preferences can only be accessed in an active http request", exception.Message);
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("EUR")]
    [InlineData("JPY")]
    public void UpdateCurrency_SetsCurrencyCookie_WhenValidCurrencyProvided(string currency)
    {
        CookieOptions capturedOptions = null!;
        _mockResponseCookies.Setup(c => c.Append("currency", currency, It.IsAny<CookieOptions>()))
            .Callback<string, string, CookieOptions>((key, value, options) => capturedOptions = options);

        _preferencesService.UpdateCurrency(currency);

        _mockResponseCookies.Verify(c => c.Append("currency", currency, It.IsAny<CookieOptions>()), Times.Once);
        Assert.NotNull(capturedOptions);
        Assert.False(capturedOptions.HttpOnly);
        Assert.False(capturedOptions.Secure);
        Assert.Equal(SameSiteMode.Strict, capturedOptions.SameSite);
        Assert.True(capturedOptions.Expires.HasValue);
        Assert.True(capturedOptions.Expires.Value > DateTimeOffset.UtcNow.AddMonths(11)); // Roughly 1 year
    }

    [Theory]
    [InlineData("GBP")]
    [InlineData("CAD")]
    [InlineData("AUD")]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("usd")] // lowercase should be invalid
    public void UpdateCurrency_ThrowsArgumentException_WhenInvalidCurrencyProvided(string invalidCurrency)
    {
        Assert.Throws<ArgumentException>(() => _preferencesService.UpdateCurrency(invalidCurrency));
    }

    [Fact]
    public void UpdateCurrency_ThrowsException_WhenHttpContextIsNull()
    {
        _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns<HttpContext?>(null!);

        var exception = Assert.Throws<Exception>(() => _preferencesService.UpdateCurrency("USD"));
        Assert.Equal("The preferences can only be accessed in an active http request", exception.Message);
    }

    [Fact]
    public void UpdateCurrency_DoesNotSetCookie_WhenInvalidCurrencyProvided()
    {
        var invalidCurrency = "INVALID";

        Assert.Throws<ArgumentException>(() => _preferencesService.UpdateCurrency(invalidCurrency));
        _mockResponseCookies.VerifyNoOtherCalls();
    }
}