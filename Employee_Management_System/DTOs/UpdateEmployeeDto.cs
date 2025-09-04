namespace Employee_Management_System.DTOs
{
    // Inherits from CreateEmployeeDto, so we don't duplicate properties
    public class UpdateEmployeeDto : CreateEmployeeDto
    {
        public bool IsActive { get; set; }
    }
}
