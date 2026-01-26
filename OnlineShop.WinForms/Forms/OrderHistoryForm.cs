using OnlineShop.WinForms.Application.Models;
using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Entities;

namespace OnlineShop.WinForms.Forms;

public partial class OrderHistoryForm : Form
{
    private readonly PaginationState<OrderSearchFilter> _paginationState;
    private readonly OrderService _orderService;

    public OrderHistoryForm(PaginationState<OrderSearchFilter> paginationState, OrderService orderService)
    {
        _paginationState = paginationState;
        _orderService = orderService;

        InitializeComponent();
    }

    private async Task GetOrdersAsync()
    {
        (Order[] orders, int totalOrderCount) = await _orderService.GetOrdersAsync(_paginationState);

        dataGridView.DataSource = orders;

        UpdatePageCounter(totalOrderCount);
    }

    private async void OrderHistoryForm_Load(object sender, EventArgs e)
    {
        await GetOrdersAsync();
    }

    private void ButtonBack_Click(object sender, EventArgs e)
    {
        Close();
    }

    private async void ButtonSearch_Click(object sender, EventArgs e)
    {
        _paginationState.Filter.Text = textBoxSearch.Text;

        await GetOrdersAsync();
    }

    private void UpdatePageCounter(int totalProductCount)
    {
        _paginationState.SetTotalPageCount(totalProductCount);

        pagesLabel.Text = $"{_paginationState.CurrentPage}/{_paginationState.TotalPageCount} стр.";
    }

    private async void ButtonFirstPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetFirstPage)
        {
            return;
        }

        _paginationState.CurrentPage = 1;

        await GetOrdersAsync();
    }

    private async void ButtonPreviousPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetPreviousPage)
        {
            return;
        }

        _paginationState.CurrentPage--;

        await GetOrdersAsync();
    }

    private async void ButtonNextPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetNextPage)
        {
            return;
        }

        _paginationState.CurrentPage++;

        await GetOrdersAsync();
    }

    private async void ButtonLastPage_Click(object sender, EventArgs e)
    {
        if (!_paginationState.CanGetLastPage)
        {
            return;
        }

        _paginationState.CurrentPage = _paginationState.TotalPageCount;

        await GetOrdersAsync();
    }
}
