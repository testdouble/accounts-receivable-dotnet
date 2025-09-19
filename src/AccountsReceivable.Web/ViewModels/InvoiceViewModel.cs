
namespace AccountsReceivable.Web.ViewModels;

public class InvoiceViewModel
{
    public required Guid Id { get; set; }
    public required string Client { get; set; }
    public required string Attention { get; set; }
    public required DateTime DueDate { get; set; }
    public required string Notes { get; set; }

    public required List<LineItemViewModel> Projects { get; set; } = [];
    public required List<LineItemViewModel> Services { get; set; } = [];

    public decimal InvoiceTotal => Projects.Sum(p => p.Subtotal) + Projects.Sum(p => p.Subtotal);
    public string InvoiceIdDisplay => Id.ToString();
    public string DueDateDisplay => DueDate.ToString("MMMM dd, yyyy");
    public string NotesDisplay => string.IsNullOrWhiteSpace(Notes) ? "No notes" : Notes;
    public string InvoiceTotalDisplay => InvoiceTotal.ToString("C");
    public bool HasProjects => Projects.Count != 0;
    public bool HasServices => Services.Count != 0;
    public bool HasLineItems => HasProjects || HasServices;
}