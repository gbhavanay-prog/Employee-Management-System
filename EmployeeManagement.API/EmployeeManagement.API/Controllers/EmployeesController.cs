
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services;
using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // MAP EMPLOYEE TO RESPONSE DTO
        private EmployeeResponseDto MapToResponseDto(Employee employee)
        {
            return new EmployeeResponseDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeEmail = employee.EmployeeEmail,
                Department = employee.Department,
                JobTitle = employee.JobTitle,
                Status = employee.Status
            };
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        
        {
            try
            {
                var employees =
                    await _employeeService.GetAllEmployeesAsync();

                var response = employees.Select(MapToResponseDto).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    "An error occurred while retrieving employees.");
            }
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var employee =
                    await _employeeService.GetEmployeeByIdAsync(id);

                if (employee == null)
                {
                    return NotFound("Employee not found");
                }

                return Ok(MapToResponseDto(employee));
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    "An error occurred while retrieving employee.");
            }
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> AddEmployee(EmployeeCreateDto employee)
        {
            try
            {
                // Validate incoming employee data
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate employee name
                if (string.IsNullOrWhiteSpace(employee.EmployeeName))
                {
                    return BadRequest("Employee name is required.");
                }

                // Validate department
                //if (employee.DepartmentID <= 0)
                //{
                //    return BadRequest("Please select a valid department.");
                //}

                // Check whether email already exists
                bool emailExists = await _employeeService
                    .EmailExistsAsync(employee.EmployeeEmail.Trim());

                if (emailExists)
                {
                    return Conflict(
                        "This email address is already registered.");
                }

                // Map DTO to Employee model
                var newEmployee = new Employee
                {
                    EmployeeName = employee.EmployeeName.Trim(),
                    EmployeeEmail = employee.EmployeeEmail.Trim(),
                    Department = employee.Department.Trim(),
                    JobTitle = employee.JobTitle.Trim(),
                    Status = employee.Status.Trim(),
                    //DepartmentID = employee.DepartmentID
                };

                // Save employee
                var savedEmployee =
                    await _employeeService.AddEmployeeAsync(newEmployee);

                // Map employee to response DTO
                var response = MapToResponseDto(savedEmployee);

                return CreatedAtAction(
                    nameof(GetEmployeeById),
                    new { id = savedEmployee.EmployeeId },
                    response
                );
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "An error occurred while adding employee.");
            }
        }
        // PUT
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(
            int id, [FromBody] Employee updatedEmployee)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var employee =
                    await _employeeService.UpdateEmployeeAsync(
                        id, updatedEmployee);

                if (employee == null)
                {
                    return NotFound("Employee not found");
                }

                return Ok(MapToResponseDto(employee));
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    "An error occurred while updating employee.");
            }
        }

        // DELETE
        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                // Validate employee ID
                if (id <= 0)
                {
                    return BadRequest("Invalid employee ID.");
                }

                // Delete employee using service
                var deleted =
                    await _employeeService.DeleteEmployeeAsync(id);

                // Check whether employee exists
                if (!deleted)
                {
                    return NotFound("Employee not found.");
                }

                // Employee deleted successfully
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "An error occurred while deleting employee.");
            }
        }

        // SEARCH
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest("Search term is required");
            }

            var employees =
                await _employeeService.SearchEmployeesAsync(searchTerm);

            var response = employees.Select(MapToResponseDto).ToList();

            return Ok(response);
        }

        // FILTER
        [HttpGet("filter")]
        public async Task<IActionResult> FilterEmployees(
            string? department, string? status)
        {
            var employees =
                await _employeeService.FilterEmployeesAsync(
                    department, status);

            var response = employees.Select(MapToResponseDto).ToList();

            return Ok(response);
        }

        // SORT
        [HttpGet("sort")]
        public async Task<IActionResult> SortEmployees(
            string sortOrder = "asc")
        {
            if (sortOrder != "asc" && sortOrder != "desc")
            {
                return BadRequest(
                    "Sort order must be asc or desc");
            }

            var employees =
                await _employeeService.SortEmployeesAsync(sortOrder);

            var response = employees.Select(MapToResponseDto).ToList();

            return Ok(response);
        }

        // PAGINATION
        [HttpGet("pagination")]
        public async Task<IActionResult> GetEmployeesPaged(
            int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(
                    "Invalid page number or page size");
            }

            var employees =
                await _employeeService.GetEmployeesPagedAsync(
                    pageNumber, pageSize);

            var response = employees.Select(MapToResponseDto).ToList();

            return Ok(response);
        }
        [HttpGet("paginated")]
        public async Task<IActionResult> GetPaginatedEmployees(
     [FromQuery] EmployeeQueryDto request)
        {
            if (request.PageNumber < 1 ||
                request.PageSize < 1 ||
                request.PageSize > 100)
            {
                return BadRequest(
                    "Invalid pagination parameters."
                );
            }

            var result = await _employeeService
                .GetPaginatedEmployeesAsync(request);

            return Ok(result);
        }
        // GET DASHBOARD STATISTICS

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _employeeService
                .GetDashboardAsync();

            return Ok(result);
        }


        // GET DEPARTMENTS

        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _employeeService
                .GetDepartmentsAsync();

            return Ok(result);
        }
    }

}
