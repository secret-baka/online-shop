using System.ComponentModel.DataAnnotations;
using OnlineShop.WinForms.Core.Abstractions;
using OnlineShop.WinForms.Core.Enums;

namespace OnlineShop.WinForms.Core.Entities;

public sealed class Order : EntityBase
{
    private readonly List<OrderLine> _items = [];

    [MaxLength(50)]
    public string Number { get; private set; }

    public Guid CustomerId { get; private set; }

    [MaxLength(50)]
    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderLine> Items => [.. _items];

    public DateTime CreatedAtUtc { get; private set; }

    private Order() { }

    private Order(List<OrderLine> items)
    {
        _items = items;
    }

    public static Order Create(Guid customerId, IEnumerable<OrderLine> orderLines)
    {
        string number = GenerateNumber();

        return new Order(orderLines.ToList())
        {
            Number = number,
            CustomerId = customerId,
            Status = OrderStatus.None,
            CreatedAtUtc = DateTime.UtcNow,
        };
    }

    private static string GenerateNumber()
    {
        return string.Empty;
    }
}
