using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Services;
using OnlineShop.WinForms.Shared.Extensions;

namespace OnlineShop.WinForms.Forms;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
    }

    private void ButtonRegister_Click(object sender, EventArgs e)
    {
        buttonRegister.Enabled = false;

        if (!TryGetRegistrationData(out string fullName, out string email, out string password))
        {
            buttonRegister.Enabled = true;

            return;
        }

        using var dbContext = new ApplicationDbContext();

        if (dbContext.Users.Any(user => user.Email.ToLower() == email.ToLower()))
        {
            MessageBox.Show("Пользователь с данным адресом электронной почты уже существует", "Ошибка");

            buttonRegister.Enabled = true;

            return;
        }

        var passwordHasher = new PasswordHasher();

        User? user = User.Create(fullName, email, password, passwordHasher);

        if (user is null)
        {
            MessageBox.Show("Ошибка при регистрации пользователя", "Ошибка");

            buttonRegister.Enabled = true;

            return;
        }

        dbContext.Add(user);

        try
        {
           dbContext.SaveChanges();

            SessionService.Start(user);

            var paginationState = new PaginationState<ProductSearchFilter>(ProductSearchFilter.Create);
            var productService = new ProductService();

            var mainForm = new MainForm(paginationState, productService);

            this.NavigateTo(mainForm);
        }
        catch
        {
            MessageBox.Show("Ошибка при регистрации пользователя", "Ошибка");
        }
        finally
        {
            textBoxFullName.Text = string.Empty;
            textBoxEmail.Text = string.Empty;
            maskedTextBoxPassword.Text = string.Empty;

            buttonRegister.Enabled = true;
        }
    }

    private void ButtonBack_Click(object sender, EventArgs e)
    {
        Close();
    }

    private bool TryGetRegistrationData(out string fullName, out string email, out string password)
    {
        fullName = textBoxFullName.Text;
        email = textBoxEmail.Text;
        password = maskedTextBoxPassword.Text;

        string confirmPassword = maskedTextBoxConfirmPassword.Text;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            MessageBox.Show("Поле ФИО обязательно для заполнения", "Ошибка");

            return false;
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            MessageBox.Show("Поля электронная почта обязательно для заполнения", "Ошибка");

            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Поле пароль обязателен для заполнения", "Ошибка");

            return false;
        }

        if (string.IsNullOrWhiteSpace(password) || !email.Equals(confirmPassword, StringComparison.CurrentCultureIgnoreCase))
        {
            MessageBox.Show("Поля для ввода пароля должны совпадать", "Ошибка");

            return false;
        }

        return true;
    }
}
