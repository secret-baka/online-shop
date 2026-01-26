using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Services;

public static class SessionService
{
    public static User? CurrentUser { get; private set; }

    public static ShoppingCartService? ShoppingCart { get; private set; }

    public static bool IsSessionAlive => CurrentUser != null;

    public static void Start(User user)
    {
        if (user is null || CurrentUser is not null)
        {
            return;
        }

        CurrentUser = user;
        ShoppingCart = new ShoppingCartService();
    }

    public static void Stop()
    {
        CurrentUser = null;
        ShoppingCart = null;
    }
}
