namespace GiftList.Domain.Common.Models;

public class GridQueryBase
{
    public const int MaxPageSize = 100;

    private int _pageIndex = 0;
    private int _pageSize = 20;

    // Clamped so callers can't request negative pages or dump a whole table in one response
    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = Math.Max(0, value);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }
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