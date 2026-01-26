using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Services;
using OnlineShop.WinForms.Shared.Extensions;

namespace OnlineShop.WinForms.Forms;

public partial class AuthorizationForm : Form
{
    public AuthorizationForm()
    {
        InitializeComponent();
    }

    private void ButtonLogin_Click(object sender, EventArgs e)
    {
        buttonLogin.Enabled = false;

        if (!TryGetAuthorizationData(out string email, out string password))
        {
            buttonLogin.Enabled = true;

            return;
        }

        using var dbContext = new ApplicationDbContext();

        User? user = dbContext.Users
            .AsNoTracking()
            .FirstOrDefault(user => user.Email.ToLower() == email.ToLower());

        buttonLogin.Enabled = true;

        if (user is null)
        {
            MessageBox.Show("Неверный адрес электронной почты или пароль", "Ошибка");

            return;
        }

        textBoxEmail.Text = string.Empty;
        maskedTextBoxPassword.Text = string.Empty;

        SessionService.Start(user);

        var paginationState = new PaginationState<ProductSearchFilter>(ProductSearchFilter.Create);
        var productService = new ProductService();

        var mainForm = new MainForm(paginationState, productService);

        this.NavigateTo(mainForm);
    }

    private void ButtonRegister_Click(object sender, EventArgs e)
    {
        var registerForm = new RegisterForm();

        this.NavigateTo(registerForm);
    }

    private bool TryGetAuthorizationData(out string email, out string password)
    {
        email = textBoxEmail.Text;
        password = maskedTextBoxPassword.Text;

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            MessageBox.Show("Вы неверно ввели адрес электронной почты", "Ошибка");

            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Вы неверно ввели пароль", "Ошибка");

            return false;
        }

        return true;
    }
}
