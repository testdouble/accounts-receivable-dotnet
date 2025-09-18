namespace AccountsReceivable.Core.Entities;

public class LineItem
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? DiscountPercent { get; set; }
    public int PriceCents { get; set; }
    public int Quantity { get; set; }
}