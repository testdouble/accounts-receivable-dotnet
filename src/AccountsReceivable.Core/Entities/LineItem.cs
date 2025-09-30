namespace AccountsReceivable.Core.Entities;

public class LineItem
{
    public string Name { get; set; } = string.Empty;
    public required LineItemType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? DiscountPercent { get; set; } = null!;
    public int? PriceOverrideCents { get; set; } = null!;
    public int PriceCents { get; set; } = 1;
    public int Quantity { get; set; } = 0;
}