using Employee_Management_System.DTOs;

namespace Employee_Management_System.Services
{
    public interface IPdfService
    {
        byte[] GenerateAttendanceReportPdf(IEnumerable<AttendanceSummaryDto> data, DateTime? startDate, DateTime? endDate);
        byte[] GenerateSalaryReportPdf(IEnumerable<SalaryReportDto> data);
    }
}
