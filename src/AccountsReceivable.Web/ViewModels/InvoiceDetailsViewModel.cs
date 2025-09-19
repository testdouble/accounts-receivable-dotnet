using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.ViewModels;

public class InvoiceDetailsViewModel
{
    public Guid Id { get; set; }
    public string Client { get; set; } = string.Empty;
    public string Attention { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string Notes { get; set; } = string.Empty;

    public List<LineItemViewModel> Projects { get; set; } = new();
    public List<LineItemViewModel> Services { get; set; } = new();

    public decimal ProjectsTotal { get; set; }
    public decimal ServicesTotal { get; set; }
    public decimal InvoiceTotal { get; set; }

    // Display properties
    public string InvoiceIdDisplay => Id.ToString().Substring(0, 8);
    public string DueDateDisplay => DueDate.ToString("MMMM dd, yyyy");
    public string NotesDisplay => string.IsNullOrWhiteSpace(Notes) ? "No notes" : Notes;
    public string ProjectsTotalDisplay => ProjectsTotal.ToString("C");
    public string ServicesTotalDisplay => ServicesTotal.ToString("C");
    public string InvoiceTotalDisplay => InvoiceTotal.ToString("C");

    // Computed properties
    public bool HasProjects => Projects.Any();
    public bool HasServices => Services.Any();
    public bool HasLineItems => HasProjects || HasServices;
}

public class LineItemViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }

    // Display properties
    public string UnitPriceDisplay => UnitPrice.ToString("C");
    public string SubtotalDisplay => Subtotal.ToString("C");
}