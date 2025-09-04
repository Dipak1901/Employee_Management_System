namespace Employee_Management_System.Models
{
    public enum AttendanceStatus
    {
        Present,
        Absent,
        Leave
    }

    public class AttendanceRecord
    {
        public int Id { get; set; }

        // Foreign Key → Employee
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        // Attendance date
        public DateTime Date { get; set; }

        public AttendanceStatus Status { get; set; }

        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
    }
}
