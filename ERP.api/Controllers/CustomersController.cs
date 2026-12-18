using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/customers")]
public class CustomersController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public CustomersController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Customers.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(c => c.IsActive);

        return Ok(await query.OrderBy(c => c.CustomerName).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateCustomerRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var name = req.CustomerName.Trim();
        var email = (req.Email ?? string.Empty).Trim();
        var phone = (req.ContactNumber ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "Customer name is required." });

        bool dupName = await db.Customers.AnyAsync(c => c.CustomerName.ToLower() == name.ToLower());
        if (dupName)
            return Conflict(new { message = $"A customer named '{name}' already exists." });

        if (!string.IsNullOrWhiteSpace(email) &&
            await db.Customers.AnyAsync(c => c.Email.ToLower() == email.ToLower()))
            return Conflict(new { message = $"Email '{email}' is already registered to another customer." });

        if (!string.IsNullOrWhiteSpace(phone) &&
            !phone.Equals("N/A", StringComparison.OrdinalIgnoreCase) &&
            await db.Customers.AnyAsync(c => c.ContactNumber == phone))
            return Conflict(new { message = $"Contact number '{phone}' is already registered." });

        bool auto = string.IsNullOrWhiteSpace(req.CustomerCode);
        if (!auto && await db.Customers.AnyAsync(c => c.CustomerCode == req.CustomerCode!.Trim()))
            return Conflict(new { message = $"CustomerCode '{req.CustomerCode}' already exists." });

        var customer = new Customer
        {
            CustomerCode = auto ? CodeGenerator.Temp() : req.CustomerCode!.Trim(),
            CustomerName = name,
            ContactNumber = phone,
            Email = email,
            Address = (req.Address ?? string.Empty).Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        if (auto)
        {
            customer.CustomerCode = CodeGenerator.Format("CUS", customer.CustomerId);
            await db.SaveChangesAsync();
        }

        return Created($"/tenant/{companyId}/customers/{customer.CustomerId}", customer);
    }

        [HttpPut("{customerId:int}")]
    public async Task<IActionResult> Update(int companyId, int customerId, [FromBody] CreateCustomerRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId);
        if (customer is null) return NotFound();

        var name = req.CustomerName.Trim();
        var email = (req.Email ?? string.Empty).Trim();
        var phone = (req.ContactNumber ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "Customer name is required." });

        if (await db.Customers.AnyAsync(c => c.CustomerId != customerId && c.CustomerName.ToLower() == name.ToLower()))
            return Conflict(new { message = $"A customer named '{name}' already exists." });

        if (!string.IsNullOrWhiteSpace(email) &&
            await db.Customers.AnyAsync(c => c.CustomerId != customerId && c.Email.ToLower() == email.ToLower()))
            return Conflict(new { message = $"Email '{email}' is already registered." });

        if (!string.IsNullOrWhiteSpace(phone) &&
            !phone.Equals("N/A", StringComparison.OrdinalIgnoreCase) &&
            await db.Customers.AnyAsync(c => c.CustomerId != customerId && c.ContactNumber == phone))
            return Conflict(new { message = $"Contact number '{phone}' is already registered." });

        customer.CustomerName = name;
        customer.ContactNumber = phone;
        customer.Email = email;
        customer.Address = (req.Address ?? string.Empty).Trim();

        await db.SaveChangesAsync();
        return Ok(customer);
    }

    [HttpPut("{customerId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int customerId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId);
        if (customer is null) return NotFound();
        customer.IsActive = false;
        customer.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(customer);
    }

    [HttpPut("{customerId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int customerId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId);
        if (customer is null) return NotFound();
        customer.IsActive = true;
        customer.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(customer);
    }
}