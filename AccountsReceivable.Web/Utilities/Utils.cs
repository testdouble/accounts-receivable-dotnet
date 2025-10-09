
namespace AccountsReceivable.Web.Utilities;

public static class Utils
{
    public static string FormatMoney(int priceCents)
    {
        return "$" + priceCents / 100m;
    }
}
