using Microsoft.EntityFrameworkCore;
using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Entities;
using OnlineShop.WinForms.Database;
using OnlineShop.WinForms.Services;

namespace OnlineShop.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly PaginationState<ProductSearchFilter> _paginationState;
    private readonly ProductService _productService;

    private Guid _selectedProductId;

    public MainForm(PaginationState<ProductSearchFilter> paginationState, ProductService productService)
    {
        _paginationState = paginationState;
        _productService = productService;

        InitializeComponent();
    }

    private async Task GetProductsAsync()
    {
        (Product[] products, int totalProductCount) = await _productService.GetProductsAsync(_paginationState);

        dataGridView.DataSource = products;

        UpdatePageCounter(totalProductCount);
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        await GetProductsAsync();
    }

    private void ButtonClose_Click(object sender, EventArgs e)
    {
        SessionService.Stop();

        Close();
    }

    private async void ButtonNextPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetNextPage)
        {
            return;
        }

        _paginationState.CurrentPage++;

        await GetProductsAsync();
    }

    private async void ButtonPreviousPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetPreviousPage)
        {
            return;
        }

        _paginationState.CurrentPage--;

        await GetProductsAsync();
    }

    private async void ButtonSearch_Click(object sender, EventArgs e)
    {
        _paginationState.Filter.Text = textBoxSearch.Text;

        await GetProductsAsync();
    }

    private async void ButtonFirstPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetFirstPage)
        {
            return;
        }

        _paginationState.CurrentPage = 1;

        await GetProductsAsync();
    }

    private async void ButtonLastPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetLastPage)
        {
            return;
        }

        _paginationState.CurrentPage = _paginationState.TotalPageCount;

        await GetProductsAsync();
    }

    private void UpdatePageCounter(int totalProductCount)
    {
        _paginationState.SetTotalPageCount(totalProductCount);

        pagesLabel.Text = $"{_paginationState.CurrentPage}/{_paginationState.TotalPageCount} стр.";
    }

    private void DataGridView_MouseDown(object sender, MouseEventArgs e)
    {
        int? currentMouseOverRow = dataGridView.HitTest(e.X, e.Y)?.RowIndex;

        if (!currentMouseOverRow.HasValue || currentMouseOverRow < 0)
        {
            return;
        }

        if (dataGridView.Rows[currentMouseOverRow.Value].Cells[0].Value is Guid selectedProductId)
        {
            _selectedProductId = selectedProductId;
        }
    }

    private void DataGridView_MouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
        {
            contextMenuStrip.Show(MousePosition, ToolStripDropDownDirection.Right);
        }
    }

    private async void ProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (_selectedProductId == Guid.Empty)
        {
            return;
        }

        using var dbContext = new ApplicationDbContext();

        Product? product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == _selectedProductId);

        if (product is null)
        {
            return;   
        }

        var productDetailsForm = new ProductDetailsForm(product);

        productDetailsForm.ShowDialog();
    }

    private async void AddToCartToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (_selectedProductId == Guid.Empty)
        {
            return;
        }

        using var dbContext = new ApplicationDbContext();

        Product? product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == _selectedProductId);

        if (product is null)
        {
            return;
        }

        SessionService.ShoppingCart.AddProduct(product);
    }
}
