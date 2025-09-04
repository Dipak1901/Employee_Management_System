using Employee_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // reports are admin-only (change if needed)
    public class ReportsController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IDepartmentService _departmentService;
        private readonly IPdfService _pdfService;

        public ReportsController(
            IAttendanceService attendanceService,
            IDepartmentService departmentService,
            IPdfService pdfService)
        {
            _attendanceService = attendanceService;
            _departmentService = departmentService;
            _pdfService = pdfService;
        }

        // GET api/reports/attendance-pdf?startDate=2025-01-01&endDate=2025-01-31
        [HttpGet("attendance-pdf")]
        public async Task<IActionResult> GetAttendancePdf([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var summary = await _attendanceService.GetAttendanceSummaryAsync(startDate, endDate);
            var pdfBytes = _pdfService.GenerateAttendanceReportPdf(summary, startDate, endDate);

            var fileName = $"attendance-summary_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        // GET api/reports/salary-pdf
        [HttpGet("salary-pdf")]
        public async Task<IActionResult> GetSalaryPdf()
        {
            var report = await _departmentService.GetSalaryReportAsync();
            var pdfBytes = _pdfService.GenerateSalaryReportPdf(report);

            var fileName = $"salary-report_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
