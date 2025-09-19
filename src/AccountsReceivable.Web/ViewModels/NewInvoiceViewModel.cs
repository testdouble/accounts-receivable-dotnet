using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.ViewModels;

public class NewInvoiceViewModel
{
    public Invoice Invoice { get; set; } = new();
    public List<Client> Clients { get; set; } = new();
}