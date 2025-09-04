public class AttendanceSummaryDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int TotalDays { get; set; }
    public int DaysPresent { get; set; }
    public int DaysAbsent { get; set; }
    public int DaysOnLeave { get; set; }
    public double AttendancePercentage
    {
        get
        {
            return TotalDays == 0 ? 0 : ((double)DaysPresent / TotalDays) * 100;
        }
    }
}
