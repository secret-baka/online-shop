using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Database.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasMany(order => order.Items).WithOne();

        builder.HasIndex(order => order.Number).IsUnique();

        builder.HasIndex(order => order.CustomerId);
    }
}
