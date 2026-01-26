using System.ComponentModel.DataAnnotations;
using OnlineShop.WinForms.Core.Abstractions;
using OnlineShop.WinForms.Core.Enums;

namespace OnlineShop.WinForms.Core.Entities;

public sealed class Product : EntityBase
{
    [MaxLength(50)]
    public string Name { get; private set; }

    [MaxLength(150)]
    public string? Description { get; private set; }

    [MaxLength(50)]
    public ProductCategory Category { get; private set; }

    public decimal Price { get; private set; }

    public int AvailableAmount { get; private set; }

    public DateOnly CreatedAtUtc { get; private set; }

    private Product() { }
}
