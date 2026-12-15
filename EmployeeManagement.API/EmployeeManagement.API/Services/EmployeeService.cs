using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace EmployeeManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL EMPLOYEES
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        // GET EMPLOYEE BY ID
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        // ADD EMPLOYEE
        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            await _context.SaveChangesAsync();

            return employee;
        }

        // UPDATE EMPLOYEE
        public async Task<Employee?> UpdateEmployeeAsync(
            int id, Employee updatedEmployee)
        {
            var employee = await GetEmployeeByIdAsync(id);

            if (employee == null)
                return null;

            employee.EmployeeName = updatedEmployee.EmployeeName;
            employee.EmployeeEmail = updatedEmployee.EmployeeEmail;
            employee.Department = updatedEmployee.Department;
            employee.JobTitle = updatedEmployee.JobTitle;
            employee.Status = updatedEmployee.Status;
            //employee.DepartmentID = updatedEmployee.DepartmentID;

            await _context.SaveChangesAsync();

            return employee;
        }

        // DELETE EMPLOYEE
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await GetEmployeeByIdAsync(id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<List<Employee>> SearchEmployeesAsync(String searchTerm)
        {
            return await _context.Employees.Where(e => e.EmployeeName.Contains(searchTerm) || e.EmployeeEmail.Contains(searchTerm)).ToListAsync();
        }

        public async Task<List<Employee>> FilterEmployeesAsync(string? department, string? status)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(e => e.Department == department);
            }
            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(e => e.Status == status);
            }
            return await query.ToListAsync();
        }

        public async Task<List<Employee>> SortEmployeesAsync(string sortOrder)
        { 
            var query = _context.Employees.AsQueryable();
            if(sortOrder == "desc")
            
            {   query = query.OrderByDescending(e => e.EmployeeName);

            }
    else
            {
      query = query.OrderBy(e => e.EmployeeName);
    }
            return await query.ToListAsync();

}
        public async Task<List<Employee>> GetEmployeesPagedAsync(
    int pageNumber, int pageSize)
        {
            return await _context.Employees
                .OrderBy(e => e.EmployeeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Employees
                .AnyAsync(e => e.EmployeeEmail == email);
        }
        public async Task<PaginatedResult<Employee>>
    GetPaginatedEmployeesAsync(
        EmployeeQueryDto request)
        {
            var query = _context.Employees
                .AsNoTracking()
                .AsQueryable();

            // SEARCH EMPLOYEES

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                string search = request.Search.Trim();

                query = query.Where(e =>
                    e.EmployeeName.Contains(search) ||
                    e.EmployeeEmail.Contains(search) ||
                    e.JobTitle.Contains(search)
                );
            }

            // FILTER BY DEPARTMENT

            if (!string.IsNullOrWhiteSpace(request.Department))
            {
                query = query.Where(e =>
                    e.Department == request.Department
                );
            }

            // FILTER BY STATUS

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(e =>
                    e.Status == request.Status
                );
            }

            // COUNT MATCHING RECORDS

            int totalRecords = await query.CountAsync();

            // SORT EMPLOYEES

            query = request.SortBy.ToLowerInvariant() switch
            {
                "employeename" => request.SortAscending
                    ? query.OrderBy(e => e.EmployeeName)
                           .ThenBy(e => e.EmployeeId)
                    : query.OrderByDescending(e => e.EmployeeName)
                           .ThenBy(e => e.EmployeeId),

                "employeeemail" => request.SortAscending
                    ? query.OrderBy(e => e.EmployeeEmail)
                           .ThenBy(e => e.EmployeeId)
                    : query.OrderByDescending(e => e.EmployeeEmail)
                           .ThenBy(e => e.EmployeeId),

                "department" => request.SortAscending
                    ? query.OrderBy(e => e.Department)
                           .ThenBy(e => e.EmployeeId)
                    : query.OrderByDescending(e => e.Department)
                           .ThenBy(e => e.EmployeeId),

                "jobtitle" => request.SortAscending
                    ? query.OrderBy(e => e.JobTitle)
                           .ThenBy(e => e.EmployeeId)
                    : query.OrderByDescending(e => e.JobTitle)
                           .ThenBy(e => e.EmployeeId),

                "status" => request.SortAscending
                    ? query.OrderBy(e => e.Status)
                           .ThenBy(e => e.EmployeeId)
                    : query.OrderByDescending(e => e.Status)
                           .ThenBy(e => e.EmployeeId),

                _ => request.SortAscending
                    ? query.OrderBy(e => e.EmployeeId)
                    : query.OrderByDescending(e => e.EmployeeId)
            };

            // PAGINATION

            int totalPages = (int)Math.Ceiling(
                (double)totalRecords / request.PageSize
            );

            int pageNumber = Math.Min(
                request.PageNumber,
                Math.Max(1, totalPages)
            );

            var employees = await query
                .Skip((pageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // RETURN RESPONSE

            return new PaginatedResult<Employee>
            {
                Data = employees,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }
        // GET DASHBOARD STATISTICS

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var query = _context.Employees.AsNoTracking();

            int totalEmployees = await query.CountAsync();

            int activeEmployees = await query.CountAsync(e =>
                e.Status != null &&
                e.Status.ToLower() == "active"
            );

            int inactiveEmployees = await query.CountAsync(e =>
                e.Status != null &&
                e.Status.ToLower() == "inactive"
            );

            int totalDepartments = await query
                .Where(e =>
                    e.Department != null &&
                    e.Department.Trim() != ""
                )
                .Select(e => e.Department.Trim().ToLower())
                .Distinct()
                .CountAsync();

                       return new DashboardDto
            {
                TotalEmployees = totalEmployees,
                ActiveEmployees = activeEmployees,
                InactiveEmployees = inactiveEmployees,
                TotalDepartments = totalDepartments
            };
        }


        // GET UNIQUE DEPARTMENTS

        // GET UNIQUE DEPARTMENTS

        public async Task<List<string>> GetDepartmentsAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .Where(e =>
                    e.Department != null &&
                    e.Department.Trim() != ""
                )
                .Select(e => e.Department.Trim())
                .Distinct()
                .OrderBy(department => department)
                .ToListAsync();
        }

    }
}