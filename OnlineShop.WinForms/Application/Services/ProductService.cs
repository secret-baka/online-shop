using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Application.Enums;
using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Core.Enums;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Shared;

namespace OnlineShop.WinForms.Application.Services;

public sealed class ProductService
{
    public async Task<(Product[] Products, int TotalProductCount)> GetProductsAsync(
        PaginationState<ProductSearchFilter> state)
    {
        ProductSearchFilter filter = state.Filter;

        using var dbContext = new ApplicationDbContext();

        IQueryable<Product> query = dbContext.Products.AsNoTracking();

        query = ApplySearchParameters(filter, query);

        query = ApplySortFilter(filter.SortBy, query);

        query = ApplyCategoryFilter(filter.Category, query);

        Product[] products = query
            .Skip(Constants.PageSize * (state.CurrentPage - 1))
            .Take(Constants.PageSize)
            .ToArray();

        int totalProductCount = query.Count();

        return (products, totalProductCount);
    }

    private IQueryable<Product> ApplySearchParameters(ProductSearchFilter filter, IQueryable<Product> query)
    {
        if (!filter.IsTextStringOrWhiteSpace)
        {
            string text = filter.Text.ToLower();

            query = query.Where(product =>
                product.Name.ToLower().Contains(text) ||
                product.Description.ToLower().Contains(text));
        }

        return query;
    }

    private IQueryable<Product> ApplySortFilter(SearchType sortBy, IQueryable<Product> query)
    {
        return sortBy switch
        {
            SearchType.ByCreatedDate => query.OrderByDescending(product => product.CreatedAtUtc),
            SearchType.ByPriceAsc => query.OrderBy(product => product.Price),
            SearchType.ByPriceDesc => query.OrderByDescending(product => product.Price),
            _ => query
        };
    }

    private IQueryable<Product> ApplyCategoryFilter(ProductCategory? category, IQueryable<Product> query)
    {
        if (category != null)
        {
            query = query.Where(product => product.Category == category.Value);
        }

        return query;
    }
}
