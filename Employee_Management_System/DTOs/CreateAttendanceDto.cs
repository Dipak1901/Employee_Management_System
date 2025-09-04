namespace Employee_Management_System.DTOs
{
    public class CreateAttendanceDto
    {
        public int EmployeeId { get; set; }      // must match existing employee
        public DateTime Date { get; set; }       // day of attendance
        public bool IsPresent { get; set; }      // true = present, false = absent
    }
}
