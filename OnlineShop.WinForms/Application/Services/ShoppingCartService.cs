using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Application.Services;

public sealed class ShoppingCartService
{
    private readonly Dictionary<Product, int> _products = [];

    public IReadOnlyCollection<CartItem> Items => _products.Select(product => 
        new CartItem(
            product.Key.Id,
            product.Key.Name,
            product.Key.Price * product.Value,
            product.Value))
        .ToList();

    public IReadOnlyDictionary<Product, int> Products => _products.AsReadOnly();

    public void AddProduct(Product product)
    {
        if (product is null)
        {
            return;
        }

        if (_products.TryGetValue(product, out int quantity))
        {
            _products[product] = quantity + 1; 
        }
        else
        {
            _products.TryAdd(product, 1);
        }
    }

    public void RemoveProduct(Product product)
    {
        if (product is null)
        {
            return;
        }

        if (!_products.TryGetValue(product, out int quantity))
        {
            return;
        }

        if (quantity - 1 <= 0)
        {
            _products.Remove(product);
        }
        else
        {
            _products[product] = quantity - 1;
        }
    }

    public void DeleteProduct(Product product)
    {
        if (product is null)
        {
            return;
        }

        if (!_products.ContainsKey(product))
        {
            return;
        }

        _products.Remove(product);
    }

    public void Clear() => _products.Clear();
}
