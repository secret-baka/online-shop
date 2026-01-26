using OnlineShop.WinForms.Application.Enums;
using OnlineShop.WinForms.Core.Enums;

namespace OnlineShop.WinForms.Application.Models;

public sealed record ProductSearchFilter
{
    private string _text = string.Empty;

    public string Text
    {
        get => _text;
        set => _text = value?.Trim();
    }

    public SearchType SortBy { get; private set; } 

    public ProductCategory? Category { get; private set; }

    public bool IsTextStringOrWhiteSpace => string.IsNullOrWhiteSpace(Text);

    private ProductSearchFilter() { }

    public static ProductSearchFilter Create()
    {
        return new ProductSearchFilter
        {
            Text = "",
            SortBy = SearchType.ByCreatedDate,
            Category = null
        };
    }
}