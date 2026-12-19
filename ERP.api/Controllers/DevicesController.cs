using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("devices")]
public class DevicesController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;

    public DevicesController(MasterErpDbContext masterDb)
    {
        _masterDb = masterDb;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeviceRequest req)
    {
        var companyExists = await _masterDb.Companies.AnyAsync(c => c.CompanyId == req.CompanyId);
        if (!companyExists)
            return NotFound(new { message = $"Company {req.CompanyId} not found." });

        var duplicate = await _masterDb.Devices.AnyAsync(d =>
            d.CompanyId == req.CompanyId && d.DeviceCode == req.DeviceCode);
        if (duplicate)
            return Conflict(new { message = $"DeviceCode '{req.DeviceCode}' already exists for this company." });

        var device = new Device
        {
            CompanyId = req.CompanyId,
            DeviceCode = req.DeviceCode.Trim(),
            DeviceName = (req.DeviceName ?? string.Empty).Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _masterDb.Devices.Add(device);
        await _masterDb.SaveChangesAsync();

        return Created($"/devices/{device.DeviceId}", new
        {
            device.DeviceId,
            device.CompanyId,
            device.DeviceCode,
            device.DeviceName,
            device.IsActive
        });
    }
}