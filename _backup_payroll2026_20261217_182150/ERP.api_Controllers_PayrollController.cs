using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/payroll")]
public class PayrollController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public PayrollController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var list = await db.PayrollRecords
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.PayrollRecordId,
                p.EmployeeId,
                EmployeeName = p.Employee.FullName,
                p.PayPeriod,
                p.GrossPay,
                p.Deductions,
                p.NetPay,
                p.Status,
                p.CreatedAt
            })
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreatePayrollRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        if (!await db.Employees.AnyAsync(e => e.EmployeeId == req.EmployeeId))
            return NotFound(new { message = "Employee not found." });

        var record = new PayrollRecord
        {
            EmployeeId = req.EmployeeId,
            PayPeriod = req.PayPeriod.Trim(),
            GrossPay = req.GrossPay,
            Deductions = req.Deductions,
            NetPay = req.GrossPay - req.Deductions,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };
        db.PayrollRecords.Add(record);
        await db.SaveChangesAsync();
        return Created($"/tenant/{companyId}/payroll/{record.PayrollRecordId}", record);
    }

    [HttpPut("{payrollId:int}/pay")]
    public async Task<IActionResult> MarkPaid(int companyId, int payrollId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var record = await db.PayrollRecords.FirstOrDefaultAsync(p => p.PayrollRecordId == payrollId);
        if (record is null) return NotFound();

        record.Status = "Paid";
        await db.SaveChangesAsync();
        return Ok(record);
    }

    [HttpPut("{payrollId:int}")]
    public async Task<IActionResult> Update(int companyId, int payrollId, [FromBody] UpdatePayrollRequest req)
    {
        if (req.GrossPay < 0 || req.Deductions < 0 || req.Deductions > req.GrossPay)
            return BadRequest(new { message = "Invalid GrossPay or Deductions." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var record = await db.PayrollRecords.FirstOrDefaultAsync(p => p.PayrollRecordId == payrollId);
        if (record is null) return NotFound();

        record.PayPeriod = req.PayPeriod.Trim();
        record.GrossPay = req.GrossPay;
        record.Deductions = req.Deductions;
        record.NetPay = req.GrossPay - req.Deductions;
        record.Status = req.Status == "Paid" ? "Paid" : "Pending";

        await db.SaveChangesAsync();
        return Ok(record);
    }
}