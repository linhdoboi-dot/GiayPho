namespace GiayPho.Models;

public sealed record PaginationViewModel(int Page, int PageCount, Func<int, string> PageUrl)
{
    public IEnumerable<int?> Items()
    {
        var pages = PageCount <= 10
            ? Enumerable.Range(1, PageCount)
            : Enumerable.Range(Math.Max(1, Page - 2), Math.Min(PageCount, Page + 2) - Math.Max(1, Page - 2) + 1)
                .Append(1).Append(PageCount).Distinct().Order();
        var previous = 0;
        foreach (var page in pages)
        {
            if (previous > 0 && page > previous + 1) yield return null;
            yield return page;
            previous = page;
        }
    }
}
