using AccountsReceivable.Web.Utilities;

namespace AccountsReceivable.Web.Tests.Utilities;

public class UtilsTests
{
    [Fact]
    public void FormatMoney_FormatsZeroCents()
    {
        var result = Utils.FormatMoney(0);

        Assert.Equal("$0", result);
    }

    [Fact]
    public void FormatMoney_FormatsWholeDollars()
    {
        var result = Utils.FormatMoney(10000);

        Assert.Equal("$100", result);
    }

    [Fact]
    public void FormatMoney_FormatsCentsWithDecimal()
    {
        var result = Utils.FormatMoney(12345);

        Assert.Equal("$123.45", result);
    }

    [Fact]
    public void FormatMoney_FormatsOneCent()
    {
        var result = Utils.FormatMoney(1);

        Assert.Equal("$0.01", result);
    }

    [Fact]
    public void FormatMoney_FormatsLargeAmount()
    {
        var result = Utils.FormatMoney(123456789);

        Assert.Equal("$1234567.89", result);
    }
}