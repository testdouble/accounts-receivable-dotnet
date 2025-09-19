using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.ViewModels;

public class InvoiceCreationViewModel
{
    public required InvoiceViewModel Invoice { get; set; }
    public required List<DropdownItem> Clients { get; set; }
}