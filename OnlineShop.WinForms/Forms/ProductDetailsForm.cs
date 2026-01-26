using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Forms;

public partial class ProductDetailsForm : Form
{
    private readonly Product _product;

    public ProductDetailsForm(Product product)
    {
        _product = product;

        InitializeComponent();
    }

    private void ProductDetails_Load(object sender, EventArgs e)
    {
        textBoxName.Text = _product.Name;
        richTextBoxDescription.Text = _product.Description;
        textBoxPrice.Text = _product.Price.ToString();
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {

    }
}
