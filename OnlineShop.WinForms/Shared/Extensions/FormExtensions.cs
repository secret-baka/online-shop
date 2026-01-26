namespace OnlineShop.WinForms.Shared.Extensions;

internal static class FormExtensions
{
    public static void NavigateTo(this Form sourceForm, Form form)
    {
        sourceForm.Hide();

        form.Show();

        form.FormClosed += (_, _) => sourceForm.Show();
        form.FormClosed -= (_, _) => sourceForm.Show();
    }
}
