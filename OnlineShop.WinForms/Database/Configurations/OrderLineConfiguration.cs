using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Database.Configurations;

internal sealed class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.HasOne<Product>().WithMany().HasForeignKey(orderLine => orderLine.ProductId);
    }
}
