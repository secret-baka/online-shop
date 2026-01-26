namespace OnlineShop.WinForms.Application.Models;

public sealed class OrderSearchFilter
{
    private string _text = string.Empty;
    
    public string Text
    {
        get => _text;
        set => _text = value?.Trim();
    }

    public bool IsTextNullOrWhiteSpace => string.IsNullOrWhiteSpace(Text);

    private OrderSearchFilter() { }

    public static OrderSearchFilter Create()
    {
        return null;
    }
}
