namespace GiftList.Domain.Common.Models;

public class GridQueryBase
{
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 20;
}

public class GridResponse<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int TotalCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageIndex > 0;
    public bool HasNextPage => PageIndex < TotalPages - 1;
}