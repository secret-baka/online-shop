using OnlineShop.WinForms.Forms;

namespace OnlineShop.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.Run(new AuthorizationForm());

        //await Task.Run(async () =>
        //{
        //    while (true)
        //    {
        //        await Task.Delay(60 * 1000);

        //        using var dbContext = new ApplicationDbContext();

        //        await dbContext.Products
        //            .ExecuteUpdateAsync(setter => setter.SetProperty(
        //                product => product.AvailableAmount,
        //                product => product.AvailableAmount + 1));
        //    }
        //});
    }
}