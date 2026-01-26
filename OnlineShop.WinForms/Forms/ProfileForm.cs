using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Services;

namespace OnlineShop.WinForms.Forms;

public partial class ProfileForm : Form
{
    public ProfileForm()
    {
        InitializeComponent();
    }

    private void ProfileForm_Load(object sender, EventArgs e)
    {
        if (!SessionService.IsSessionAlive)
        {
            Close();
        }

        User currentUser = SessionService.CurrentUser;

        textBoxEmail.Text = currentUser.Email;
        textBoxFullName.Text = currentUser.FullName;
    }

    private void ButtonLogout_Click(object sender, EventArgs e)
    {
        SessionService.Stop();

        Close();
    }

    private void ButtonBack_Click(object sender, EventArgs e)
    {
        Close();
    }

    private async void ButtonChangeFullName_Click(object sender, EventArgs e)
    {
        buttonChangeFullName.Enabled = false;

        string fullName = textBoxFullName.Text;

        User currentUser = SessionService.CurrentUser;

        if (!currentUser.ChangeFullName(fullName))
        {
            buttonChangeFullName.Enabled = true;

            return;
        }

        using var dbContext = new ApplicationDbContext();

        await dbContext.Users
            .Where(user => user.Id == currentUser.Id)
            .ExecuteUpdateAsync(setter => setter.SetProperty(user => user.FullName, user => fullName));

        buttonChangeFullName.Enabled = true;
    }

    private async void ButtonChangeEmail_Click(object sender, EventArgs e)
    {
        buttonChangeFullName.Enabled = false;

        string email = textBoxEmail.Text;

        User currentUser = SessionService.CurrentUser;

        if (!currentUser.ChangeEmail(email))
        {
            buttonChangeFullName.Enabled = true;

            return;
        }

        using var dbContext = new ApplicationDbContext();

        await dbContext.Users
            .Where(user => user.Id == currentUser.Id)
            .ExecuteUpdateAsync(setter => setter.SetProperty(user => user.Email, user => email));

        buttonChangeFullName.Enabled = true;
    }

    private async void ButtonChangePassword_Click(object sender, EventArgs e)
    {
        buttonChangePassword.Enabled = false;

        string oldPassword = maskedTextBoxOldPassword.Text;
        string newPassword = maskedTextBoxNewPassword.Text;
        string confirmPasswrod = maskedTextBoxConfirmPassword.Text;

        if (!User.IsPasswordValid(oldPassword))
        {
            buttonChangePassword.Enabled = true;

            return;
        }

        if (User.IsPasswordValid(newPassword))
        {
            buttonChangePassword.Enabled = true;

            return;
        }

        if (User.IsPasswordValid(confirmPasswrod))
        {
            buttonChangePassword.Enabled = true;

            return;
        }

        if (!newPassword.Equals(confirmPasswrod))
        {
            buttonChangePassword.Enabled = true;

            return;
        }

        User currentUser = SessionService.CurrentUser;

        var passwordHasher = new PasswordHasher();

        if (!currentUser.ChangePassword(oldPassword, newPassword, passwordHasher))
        {
            MessageBox.Show("");

            buttonChangePassword.Enabled = true;

            return;
        }

        using var dbContext = new ApplicationDbContext();

        await dbContext.Users
            .Where(user => user.Id == currentUser.Id)
            .ExecuteUpdateAsync(setter => setter.SetProperty(user => user.PasswordHash, user => currentUser.PasswordHash));

        maskedTextBoxOldPassword.Text = string.Empty;
        maskedTextBoxNewPassword.Text = string.Empty;
        maskedTextBoxConfirmPassword.Text = string.Empty;

        buttonChangePassword.Enabled = true;
    }
}
