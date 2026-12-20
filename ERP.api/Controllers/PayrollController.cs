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

    internal static void ComputePh2026Payroll(PayrollRecord r)
    {
        bool semi = !string.Equals(r.PaySchedule, "Monthly", StringComparison.OrdinalIgnoreCase);
        r.PaySchedule = semi ? "Semi-Monthly" : "Monthly";

        // 1. Gross Pay
        r.GrossPay = Math.Max(0m,
            r.BasicPay + r.OvertimeHolidayPay + r.TaxableAllowances + r.NonTaxableAllowances - r.AbsencesTardiness);

        decimal monthlyBasicEq = semi ? r.BasicPay * 2m : r.BasicPay;
        decimal divisor = semi ? 2m : 1m;

        // 2. 2026 PH Gov't Contributions (Employee Share, split by 2 on Semi-Monthly)
        // SSS: 5% of MSC (₱5,000 - ₱35,000 -> ₱250 to ₱1,750/mo)
        decimal msc = monthlyBasicEq <= 0m ? 0m : Math.Min(Math.Max(monthlyBasicEq, 5000m), 35000m);
        r.SssContribution = Math.Round((msc * 0.05m) / divisor, 2, MidpointRounding.AwayFromZero);

        // PhilHealth: 2.5% of Basic (₱10,000 floor = ₱250/mo, ₱100,000 ceiling = ₱2,500/mo)
        decimal phBase = monthlyBasicEq <= 0m ? 0m : Math.Min(Math.Max(monthlyBasicEq, 10000m), 100000m);
        r.PhilHealthContribution = Math.Round((phBase * 0.025m) / divisor, 2, MidpointRounding.AwayFromZero);

        // Pag-IBIG: 1% if <= ₱1,500 else 2% capped at ₱10,000 (₱200/mo max)
        decimal pagBase = Math.Min(monthlyBasicEq, 10000m);
        decimal pagRate = monthlyBasicEq <= 1500m ? 0.01m : 0.02m;
        r.PagIbigContribution = monthlyBasicEq <= 0m ? 0m : Math.Round((pagBase * pagRate) / divisor, 2, MidpointRounding.AwayFromZero);

        // 3. Taxable Income = Gross - (Gov't Shares + Non-Taxable De Minimis)
        decimal govTotal = r.SssContribution + r.PhilHealthContribution + r.PagIbigContribution;
        r.TaxableIncome = Math.Max(0m, r.GrossPay - govTotal - r.NonTaxableAllowances);

        // 4. BIR Revised Withholding Tax Table (Monthly converted cleanly for Semi-Monthly)
        decimal monthlyTaxable = semi ? r.TaxableIncome * 2m : r.TaxableIncome;
        decimal monthlyWht = 0m;

        if (monthlyTaxable > 666666.67m)
            monthlyWht = 183541.67m + (monthlyTaxable - 666666.67m) * 0.35m;
        else if (monthlyTaxable > 166666.67m)
            monthlyWht = 33541.67m + (monthlyTaxable - 166666.67m) * 0.30m;
        else if (monthlyTaxable > 66666.67m)
            monthlyWht = 8541.67m + (monthlyTaxable - 66666.67m) * 0.25m;
        else if (monthlyTaxable > 33333.33m)
            monthlyWht = 1875.00m + (monthlyTaxable - 33333.33m) * 0.20m;
        else if (monthlyTaxable > 20833.33m)
            monthlyWht = (monthlyTaxable - 20833.33m) * 0.15m;

        r.WithholdingTax = Math.Round(monthlyWht / divisor, 2, MidpointRounding.AwayFromZero);

        // 5. Total Deductions & Net Pay
        r.Deductions = govTotal + r.WithholdingTax + r.OtherDeductions;
        r.NetPay = Math.Max(0m, r.GrossPay - r.Deductions);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.PayrollRecords.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(p => p.IsActive);

        var list = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.PayrollRecordId,
                p.EmployeeId,
                EmployeeName = p.Employee.FullName,
                Position = p.Employee.Position,
                p.PayPeriod,
                p.PaySchedule,
                p.BasicPay,
                p.OvertimeHolidayPay,
                p.TaxableAllowances,
                p.NonTaxableAllowances,
                p.AbsencesTardiness,
                p.GrossPay,
                p.SssContribution,
                p.PhilHealthContribution,
                p.PagIbigContribution,
                p.TaxableIncome,
                p.WithholdingTax,
                p.OtherDeductions,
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
        if (req.BasicPay < 0 || req.OvertimeHolidayPay < 0 || req.TaxableAllowances < 0 ||
            req.NonTaxableAllowances < 0 || req.AbsencesTardiness < 0 || req.OtherDeductions < 0)
            return BadRequest(new { message = "Payroll amounts cannot be negative." });

        if (string.IsNullOrWhiteSpace(req.PayPeriod))
            return BadRequest(new { message = "Pay period is required." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        if (!await db.Employees.AnyAsync(e => e.EmployeeId == req.EmployeeId))
            return NotFound(new { message = "Employee not found." });

        var period = req.PayPeriod.Trim();
        if (await db.PayrollRecords.AnyAsync(r => r.EmployeeId == req.EmployeeId && r.PayPeriod == period && r.IsActive))
            return Conflict(new { message = "A payroll record for this employee and pay period already exists." });

        var record = new PayrollRecord
        {
            EmployeeId = req.EmployeeId,
            PayPeriod = req.PayPeriod.Trim(),
            PaySchedule = string.IsNullOrWhiteSpace(req.PaySchedule) ? "Semi-Monthly" : req.PaySchedule.Trim(),
            BasicPay = req.BasicPay,
            OvertimeHolidayPay = req.OvertimeHolidayPay,
            TaxableAllowances = req.TaxableAllowances,
            NonTaxableAllowances = req.NonTaxableAllowances,
            AbsencesTardiness = req.AbsencesTardiness,
            OtherDeductions = req.OtherDeductions,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        ComputePh2026Payroll(record);
        db.PayrollRecords.Add(record);
        await db.SaveChangesAsync();

        return Created($"/tenant/{companyId}/payroll/{record.PayrollRecordId}", record);
    }

    [HttpPut("{payrollId:int}")]
    public async Task<IActionResult> Update(int companyId, int payrollId, [FromBody] UpdatePayrollRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var record = await db.PayrollRecords.FirstOrDefaultAsync(p => p.PayrollRecordId == payrollId);
        if (record is null) return NotFound();
        if (string.Equals(record.Status, "Paid", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "A paid payroll record can no longer be edited." });

        record.PayPeriod = req.PayPeriod.Trim();
        record.PaySchedule = string.IsNullOrWhiteSpace(req.PaySchedule) ? "Semi-Monthly" : req.PaySchedule.Trim();
        record.BasicPay = req.BasicPay;
        record.OvertimeHolidayPay = req.OvertimeHolidayPay;
        record.TaxableAllowances = req.TaxableAllowances;
        record.NonTaxableAllowances = req.NonTaxableAllowances;
        record.AbsencesTardiness = req.AbsencesTardiness;
        record.OtherDeductions = req.OtherDeductions;
        record.Status = req.Status == "Paid" ? "Paid" : "Pending";

        ComputePh2026Payroll(record);
        await db.SaveChangesAsync();
        return Ok(record);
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
}