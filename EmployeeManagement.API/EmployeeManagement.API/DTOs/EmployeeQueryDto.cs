public class EmployeeQueryDto
{
    public string? Search { get; set; }

    public string? Department { get; set; }

    public string? Status { get; set; }

    public string SortBy { get; set; } = "employeeId";

    public bool SortAscending { get; set; } = true;

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}