namespace AccountsReceivable.Core.Entities;

public class LineItem
{
    public required string Name { get; set; }
    public required LineItemType Type { get; set; }
    public required string Description { get; set; }
    public decimal? DiscountPercent { get; set; } = null!;
    public int? PriceOverrideCents { get; set; } = null!;
    public required int PriceCents { get; set; }
    public required int Quantity { get; set; }
}