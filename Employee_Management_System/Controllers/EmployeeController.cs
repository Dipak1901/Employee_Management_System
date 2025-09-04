using Employee_Management_System.DTOs;
using Employee_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // ✅ enforce JWT on all endpoints
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // ---------------- Get All ----------------
        // Admin only → list all employees
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll()
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }

        // ---------------- Get By Id ----------------
        // Admin → any employee
        // Employee → only their own profile
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            // If Admin, allow any
            if (User.IsInRole("Admin"))
            {
                var emp = await _employeeService.GetByIdAsync(id);
                if (emp == null) return NotFound();
                return Ok(emp);
            }

            // For Employee → enforce self-access
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (appUserId == null) return Forbid();

            var empByUser = await _employeeService.GetByAppUserIdAsync(appUserId);
            if (empByUser == null) return NotFound();

            if (empByUser.Id != id) return Forbid(); // trying to access someone else

            return Ok(empByUser);
        }

        // ---------------- Create ----------------
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeDto dto)
        {
            var employee = await _employeeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        // ---------------- Update ----------------
        // Admin → update anyone
        // Employee → update only their own profile
        [Authorize(Roles = "Admin,Employee")]
        [HttpPut("{id}")]
        public async Task<ActionResult<EmployeeDto>> Update(int id, UpdateEmployeeDto dto)
        {
            if (User.IsInRole("Admin"))
            {
                var employee = await _employeeService.UpdateAsync(id, dto);
                if (employee == null) return NotFound();
                return Ok(employee);
            }

            // Employee updating self only
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (appUserId == null) return Forbid();

            var empByUser = await _employeeService.GetByAppUserIdAsync(appUserId);
            if (empByUser == null || empByUser.Id != id) return Forbid();

            var updated = await _employeeService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        // ---------------- Delete ----------------
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _employeeService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        // ---------------- Bulk Create ----------------
        [Authorize(Roles = "Admin")]
        [HttpPost("bulk")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> BulkCreate(List<CreateEmployeeDto> dtos)
        {
            var employees = await _employeeService.BulkCreateAsync(dtos);
            return Ok(employees);
        }
    }
}
