namespace CashPowerTracker.Models.ViewModels
{
    // Sorting and page numbers for the Purchases and Meter readings lists.
    public class ListPage
    {
        public const int PageSize = 10;

        public string Sort { get; set; } = "date_desc";
        public int Page { get; set; } = 1;
        public int TotalCount { get; set; }

        public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
        public int FirstItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
        public int LastItem => Math.Min(Page * PageSize, TotalCount);

        // Keeps the page number between 1 and the last page.
        public static ListPage Create(string? sort, int page, int totalCount, string[] allowedSorts)
        {
            var info = new ListPage
            {
                Sort = sort != null && allowedSorts.Contains(sort) ? sort : allowedSorts[0],
                TotalCount = totalCount
            };
            info.Page = Math.Clamp(page, 1, info.TotalPages);
            return info;
        }
    }
}
