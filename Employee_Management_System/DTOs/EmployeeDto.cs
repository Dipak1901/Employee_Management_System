namespace Employee_Management_System.DTOs
{
    // This DTO is used for reading (responses)
    public class EmployeeDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public string? AppUserId { get; set; }
    }
}
