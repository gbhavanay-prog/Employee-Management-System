namespace EmployeeManagement.API.DTOs
{
    public class PaginatedResult<T>
    {
        public List<T> Data { get; set; } = new();

        public int TotalRecords { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public int TotalPages { get; set; }

    }
}
