namespace AccountsReceivable.Web.ViewModels;

public class LineItemViewModel
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal UnitPrice { get; set; }
    public required int Quantity { get; set; }
    public required decimal Subtotal { get; set; }

    // Display properties
    public string UnitPriceDisplay => UnitPrice.ToString("C");
    public string SubtotalDisplay => Subtotal.ToString("C");
}