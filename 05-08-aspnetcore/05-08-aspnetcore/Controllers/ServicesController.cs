using CarService.DAL.Data;
using CarService.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _05_08_aspnetcore.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ServicesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceDto>>> GetAll(CancellationToken ct)
    {
        return await _db.Services
            .OrderBy(s => s.Name)
            .Select(s => s.ToDto())
            .ToListAsync(ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceDto>> GetById(int id, CancellationToken ct)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id, ct);

        if (service == null)
            return NotFound();

        return Ok(service.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ServiceDto>> Create(SaveServiceDto dto, CancellationToken ct)
    {
        bool codeExists = await _db.Services.AnyAsync(s => s.Code == dto.Code, ct);

        if (codeExists)
        {
            return Conflict(new
            {
                message = $"Service with code '{dto.Code}' already exists."
            });
        }

        var service = new Service
        {
            ServiceCategoryId = dto.ServiceCategoryId,
            Code = dto.Code,
            Name = dto.Name,
            Price = dto.Price,
            NormHours = dto.NormHours
        };

        _db.Services.Add(service);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = service.Id },
            service.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveServiceDto dto, CancellationToken ct)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id, ct);

        if (service == null)
            return NotFound();

        bool codeExists = await _db.Services.AnyAsync(s => s.Code == dto.Code && s.Id != id, ct);

        if (codeExists)
        {
            return Conflict(new
            {
                message = $"Service with code '{dto.Code}' already exists."
            });
        }

        service.ServiceCategoryId = dto.ServiceCategoryId;
        service.Code = dto.Code;
        service.Name = dto.Name;
        service.Price = dto.Price;
        service.NormHours = dto.NormHours;

        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == id, ct);

        if (service == null)
            return NotFound();

        _db.Services.Remove(service);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}