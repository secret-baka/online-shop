using OnlineShop.WinForms.Core.Abstractions;

namespace OnlineShop.WinForms.Core.Entities;

public sealed class OrderLine : EntityBase
{
    public Guid ProductId { get; private set; }

    public decimal UnitPrice { get; private set; }

    public int Amount { get; private set; }

    private OrderLine() { }

    public static OrderLine Create(Guid productId, decimal unitPrice, int amount)
    {
        return new OrderLine 
        { 
            ProductId = productId, 
            UnitPrice = unitPrice, 
            Amount = amount 
        };
    }
}
