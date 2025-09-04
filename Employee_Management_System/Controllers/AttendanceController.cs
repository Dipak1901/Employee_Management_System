using Employee_Management_System.DTOs;
using Employee_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protect endpoints with JWT
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // POST: api/attendance
        [Authorize(Roles = "Admin,Employee")]
        [HttpPost]
        public async Task<ActionResult<AttendanceDto>> MarkAttendance(CreateAttendanceDto dto)
        {
            var record = await _attendanceService.MarkAttendanceAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }

        // GET: api/attendance
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAll()
        {
            var records = await _attendanceService.GetAllAsync();
            return Ok(records);
        }

        // GET: api/attendance/{id}
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("{id}")]
        public async Task<ActionResult<AttendanceDto>> GetById(int id)
        {
            var record = await _attendanceService.GetByIdAsync(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        // PUT: api/attendance/{id}
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<AttendanceDto>> Update(int id, UpdateAttendanceDto dto)
        {
            var updated = await _attendanceService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // DELETE: api/attendance/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _attendanceService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
        // GET: api/attendance/summary
        [HttpGet("summary")]
        public async Task<ActionResult<IEnumerable<AttendanceSummaryDto>>> GetSummary([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var summary = await _attendanceService.GetAttendanceSummaryAsync(startDate, endDate);
            return Ok(summary);
        }

    }
}
