namespace AccountsReceivable.Core.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public string Client { get; set; } = string.Empty;
    public string Attention { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int NetDays { get; set; } = 30;
    public string Notes { get; set; } = string.Empty;
    public List<LineItem> Projects { get; set; } = [];
    public List<LineItem> Services { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public string OriginalCurrency { get; set; } = "USD";
}