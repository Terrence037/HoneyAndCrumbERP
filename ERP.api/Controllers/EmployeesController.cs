using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/employees")]
public class EmployeesController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public EmployeesController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Employees.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(e => e.IsActive);

        var list = await query
            .OrderBy(e => e.FullName)
            .Select(e => new
            {
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                e.Position,
                e.BaseSalary,
                e.BranchId,
                BranchName = e.Branch != null ? e.Branch.BranchName : "(Main)",
                e.HireDate,
                e.IsActive,
                e.ArchivedAt
            })
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateEmployeeRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        bool auto = string.IsNullOrWhiteSpace(req.EmployeeCode);
        if (!auto && await db.Employees.AnyAsync(e => e.EmployeeCode == req.EmployeeCode!.Trim()))
            return Conflict(new { message = $"EmployeeCode '{req.EmployeeCode}' already exists." });

        var emp = new Employee
        {
            EmployeeCode = auto ? CodeGenerator.Temp() : req.EmployeeCode!.Trim(),
            FullName = req.FullName.Trim(),
            Position = req.Position.Trim(),
            BaseSalary = req.BaseSalary,
            BranchId = req.BranchId,
            HireDate = DateTime.UtcNow,
            IsActive = true
        };
        db.Employees.Add(emp);
        await db.SaveChangesAsync();

        if (auto)
        {
            emp.EmployeeCode = CodeGenerator.Format("EMP", emp.EmployeeId);
            await db.SaveChangesAsync();
        }

        return Created($"/tenant/{companyId}/employees/{emp.EmployeeId}", emp);
    }

    [HttpPut("{employeeId:int}")]
    public async Task<IActionResult> Update(int companyId, int employeeId, [FromBody] UpdateEmployeeRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.FullName) || req.BaseSalary < 0)
            return BadRequest(new { message = "Valid Full Name and Base Salary are required." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var emp = await db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (emp is null) return NotFound();

        emp.FullName = req.FullName.Trim();
        emp.Position = req.Position.Trim();
        emp.BaseSalary = req.BaseSalary;
        emp.BranchId = req.BranchId;

        await db.SaveChangesAsync();
        return Ok(emp);
    }

    [HttpPut("{employeeId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int employeeId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var emp = await db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (emp is null) return NotFound();
        emp.IsActive = false;
        emp.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(emp);
    }

    [HttpPut("{employeeId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int employeeId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var emp = await db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (emp is null) return NotFound();
        emp.IsActive = true;
        emp.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(emp);
    }
}