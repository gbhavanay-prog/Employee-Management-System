using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task<Employee> AddEmployeeAsync(Employee employee);

        Task<Employee?> UpdateEmployeeAsync(
            int id, Employee updatedEmployee);

        Task<bool> DeleteEmployeeAsync(int id);
        Task<List<Employee>> SearchEmployeesAsync(string searchTerm);

        Task<List<Employee>> FilterEmployeesAsync(string? department, string? status);
        Task<List<Employee>> SortEmployeesAsync(string sortOrder);
        Task<List<Employee>> GetEmployeesPagedAsync(int pageNumber, int pageSize);
        Task<bool> EmailExistsAsync(string email);
        Task<PaginatedResult<Employee>>
    GetPaginatedEmployeesAsync(
        EmployeeQueryDto request
    );
        Task<DashboardDto> GetDashboardAsync();

        Task<List<string>> GetDepartmentsAsync();
    }
}