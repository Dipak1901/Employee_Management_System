using AutoMapper;
using Employee_Management_System.Data;
using Employee_Management_System.DTOs;
using Employee_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AttendanceService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AttendanceDto> MarkAttendanceAsync(CreateAttendanceDto dto)
        {
            // Ensure employee exists
            var employee = await _context.Employees.FindAsync(dto.EmployeeId);
            if (employee == null)
                throw new Exception("Employee not found");

            var record = _mapper.Map<AttendanceRecord>(dto);

            _context.AttendanceRecords.Add(record);
            await _context.SaveChangesAsync();

            // Load employee for EmployeeName
            await _context.Entry(record).Reference(a => a.Employee).LoadAsync();

            return _mapper.Map<AttendanceDto>(record);
        }

        public async Task<AttendanceDto?> GetByIdAsync(int id)
        {
            var record = await _context.AttendanceRecords
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.Id == id);

            return record == null ? null : _mapper.Map<AttendanceDto>(record);
        }

        public async Task<IEnumerable<AttendanceDto>> GetAllAsync()
        {
            var records = await _context.AttendanceRecords
                .Include(a => a.Employee)
                .ToListAsync();

            return _mapper.Map<List<AttendanceDto>>(records);
        }

        public async Task<AttendanceDto?> UpdateAsync(int id, UpdateAttendanceDto dto)
        {
            var record = await _context.AttendanceRecords
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (record == null) return null;

            _mapper.Map(dto, record);
            await _context.SaveChangesAsync();

            return _mapper.Map<AttendanceDto>(record);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var record = await _context.AttendanceRecords.FindAsync(id);
            if (record == null) return false;

            _context.AttendanceRecords.Remove(record);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.AttendanceRecords
                .Include(a => a.Employee)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.Date <= endDate.Value);

            var grouped = await query
          .GroupBy(a => new { a.EmployeeId, a.Employee.FirstName, a.Employee.LastName })
           .Select(g => new AttendanceSummaryDto
           {
             EmployeeId = g.Key.EmployeeId,
              EmployeeName = g.Key.FirstName + " " + g.Key.LastName,
             TotalDays = g.Count(),
              DaysPresent = g.Count(r => r.Status == AttendanceStatus.Present),
              DaysAbsent = g.Count(r => r.Status == AttendanceStatus.Absent),
              DaysOnLeave = g.Count(r => r.Status == AttendanceStatus.Leave)

               // Optional: you could also add Leave count
           })
           .ToListAsync();


            return grouped;
        }

    }
}
