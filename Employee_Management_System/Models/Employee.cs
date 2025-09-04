using DocumentFormat.OpenXml.Bibliography;

namespace Employee_Management_System.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; } = true;

      
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }



        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
