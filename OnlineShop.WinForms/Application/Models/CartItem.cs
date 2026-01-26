namespace OnlineShop.WinForms.Application.Models;

public sealed record CartItem(
    Guid Id,
    string Name,
    decimal TotalPrice,
    int Quantity);
