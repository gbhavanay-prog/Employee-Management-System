using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Employee name must be between 2 and 50 characters")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Employee email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string EmployeeEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job title is required")]
        public string JobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } = string.Empty;

        //[Range(1, int.MaxValue,
          //  ErrorMessage = "Please select a valid department")]
        //public int DepartmentID { get; set; }
    }
}