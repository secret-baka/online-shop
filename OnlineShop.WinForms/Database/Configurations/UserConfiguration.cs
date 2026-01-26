using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Database.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(user => user.Email).IsUnique();

        builder.HasMany(user => user.Orders).WithOne().HasForeignKey(order => order.CustomerId);
    }
}
