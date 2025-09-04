namespace Employee_Management_System.DTOs
{
    public class CreateEmployeeDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // Use DateTime (works on all supported SDKs)
        public DateTime HireDate { get; set; }

        // decimal for money
        public decimal Salary { get; set; }

        // nullable to allow "no department assigned"
        public int? DepartmentId { get; set; }

        
    }
}
