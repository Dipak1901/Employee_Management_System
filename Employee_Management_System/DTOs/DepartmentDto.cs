namespace Employee_Management_System.DTOs
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // optional: show how many employees are in the department
        public int EmployeeCount { get; set; }
    }
}
