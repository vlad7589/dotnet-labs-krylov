using CarService.DAL.Data;
using CarService.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _05_08_aspnetcore.Controllers;

[ApiController]
[Route("api/service-categories")]
public class ServiceCategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ServiceCategoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServiceCategoryDto>>> GetAll(CancellationToken ct)
    {
        return await _db.ServiceCategories
            .OrderBy(sc => sc.Name)
            .Select(sc => sc.ToDto())
            .ToListAsync(ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceCategoryDto>> GetById(int id, CancellationToken ct)
    {
        var category = await _db.ServiceCategories.FirstOrDefaultAsync(sc => sc.Id == id, ct);

        if (category == null)
            return NotFound();

        return Ok(category.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ServiceCategoryDto>> Create(SaveServiceCategoryDto dto, CancellationToken ct)
    {
        var category = new ServiceCategory
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _db.ServiceCategories.Add(category);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = category.Id },
            category.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveServiceCategoryDto dto, CancellationToken ct)
    {
        var category = await _db.ServiceCategories.FirstOrDefaultAsync(sc => sc.Id == id, ct);

        if (category == null)
            return NotFound();

        category.Name = dto.Name;
        category.Description = dto.Description;

        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await _db.ServiceCategories.FirstOrDefaultAsync(sc => sc.Id == id, ct);

        if (category == null)
            return NotFound();

        _db.ServiceCategories.Remove(category);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
