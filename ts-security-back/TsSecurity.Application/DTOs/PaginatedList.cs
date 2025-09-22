namespace TsSecurity.Application.DTOs
{

    public class PaginatedRequest
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public string? SortField { get; set; }
        public int SortOrder { get; set; }
        public string? TextSearch { get; set; }
    }

    public class PaginatedList<T>
    {
        public IReadOnlyCollection<T> Items { get; }
        public int PageNumber { get; }
        public int PageSize { get; }
        public int TotalPages { get; }
        public int TotalCount { get; }

        public PaginatedList(IReadOnlyCollection<T> items, int count, int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = count;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            Items = items;
        }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }

}