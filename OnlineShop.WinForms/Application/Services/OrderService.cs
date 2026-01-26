using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Services;
using OnlineShop.WinForms.Shared;

namespace OnlineShop.WinForms.Application.Services;

public sealed class OrderService
{
    public async Task<(Order[] Orders, int TotalOrderCount)> GetOrdersAsync(
        PaginationState<OrderSearchFilter> state)
    {
        Guid currentUserId = SessionService.CurrentUser?.Id ?? Guid.Empty;

        if (currentUserId == Guid.Empty)
        {
            return ([], 0);
        }

        using var dbContext = new ApplicationDbContext();

        IQueryable<Order> query = dbContext.Orders
            .AsNoTracking()
            .Where(order => order.CustomerId == currentUserId)
            .OrderByDescending(order => order.CreatedAtUtc);

        OrderSearchFilter filter = state.Filter;

        if (!filter.IsTextNullOrWhiteSpace)
        {
            query = query.Where(order => order.Number.ToLower() == filter.Text.ToLower());
        }

        Order[] orders = await query
            .Skip(Constants.PageSize * (state.CurrentPage - 1))
            .Take(Constants.PageSize)
            .ToArrayAsync();

        int totalOrderCount = await query.CountAsync();

        return (orders, totalOrderCount);
    }
}
