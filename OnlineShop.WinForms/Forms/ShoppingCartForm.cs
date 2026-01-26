using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Services;

namespace OnlineShop.WinForms.Forms;

public partial class ShoppingCartForm : Form
{
    private static readonly ShoppingCartService ShoppingCart = SessionService.ShoppingCart;

    public ShoppingCartForm()
    {
        InitializeComponent();
    }

    private void ShoppingCartForm_Load(object sender, EventArgs e)
    {
        if (!SessionService.IsSessionAlive)
        {
            Close();

            return;
        }

        IReadOnlyCollection<CartItem> cartItems = ShoppingCart.Items;

        if (!cartItems.Any())
        {
            MessageBox.Show("Ваша корзина пуста!", "Уведомление");

            Close();

            return;
        }

        dataGridView.DataSource = cartItems;
    }

    private void PlaceOrderButton_Click(object sender, EventArgs e)
    {
        using var dbContext = new ApplicationDbContext();

        Guid customerId = SessionService.CurrentUser.Id;

        IEnumerable<OrderLine> orderLines = GetOrderLinesByProducts(ShoppingCart.Products);

        var order = Order.Create(customerId, orderLines);

        dbContext.Add(order);

        try
        {
            dbContext.SaveChanges();

            ShoppingCart.Clear();

            MessageBox.Show("Заказ успешно оформлен", "Уведомление");

            Close();
        }
        catch
        {
            MessageBox.Show("Произошла ошибка при оформлении заказа", "Ошибка");
        }
    }

    private IEnumerable<OrderLine> GetOrderLinesByProducts(IReadOnlyDictionary<Product, int> products)
    {
        foreach (var product in products)
        {
            yield return OrderLine.Create(product.Key.Id, product.Key.Price, product.Value);
        }
    }
}
