using Employee_Management_System.DTOs;

namespace Employee_Management_System.Services
{
    public interface IAttendanceService
    {
        Task<AttendanceDto> MarkAttendanceAsync(CreateAttendanceDto dto);
        Task<AttendanceDto?> GetByIdAsync(int id);
        Task<IEnumerable<AttendanceDto>> GetAllAsync();
        Task<AttendanceDto?> UpdateAsync(int id, UpdateAttendanceDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime? startDate, DateTime? endDate);

    }
}
