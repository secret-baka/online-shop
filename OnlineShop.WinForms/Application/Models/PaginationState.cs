using OnlineShop.WinForms.Shared;

namespace OnlineShop.WinForms.Application.Models;

public sealed class PaginationState<T>(Func<T> factory) where T : class
{
    public int CurrentPage { get; set; } = 1;

    public int TotalPageCount { get; private set; }

    public T Filter { get; private set; } = factory();

    public bool CanGetNextPage => CurrentPage + 1 < TotalPageCount;

    public bool CanGetPreviousPage => CurrentPage - 1 > 0;

    public bool CanGetFirstPage => TotalPageCount > 0 && CurrentPage != 1;

    public bool CanGetLastPage => TotalPageCount > 0 && CurrentPage != TotalPageCount;

    public void SetTotalPageCount(int totalItemCount)
    {
        TotalPageCount = (int)Math.Ceiling(totalItemCount / (double)Constants.PageSize);
    }
}