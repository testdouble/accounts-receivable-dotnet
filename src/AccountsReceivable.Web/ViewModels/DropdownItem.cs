using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Web.ViewModels;

public class DropdownItem
{
    public required string Key { get; set; }
    public required string Name { get; set; }
    public required bool Selected { get; set; }
}