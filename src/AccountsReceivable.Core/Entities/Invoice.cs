namespace AccountsReceivable.Core.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public string Client { get; set; } = string.Empty;
    public string Attention { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<LineItem> Projects { get; set; } = new();
    public List<LineItem> Services { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public string OriginalCurrency { get; set; } = "USD";
}