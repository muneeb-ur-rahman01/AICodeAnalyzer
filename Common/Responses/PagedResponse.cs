namespace AICodeAnalyzer.Common.Responses
{
    public class PagedResponse<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

        public int PageNumber { get; set; }
        
        public int PageSize { get; set; }

        public int TotalRecords { get; set; }
        public int TotalPages => 
            (int)Math.Ceiling((double)TotalRecords / PageSize);
        public bool HasPreviousPage => PageNumber > 1;

        public bool HasNextPage => PageNumber < TotalPages;
    }
}
