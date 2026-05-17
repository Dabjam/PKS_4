using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PKS_4.Data;

namespace PKS_4.Controllers;

public class CitiesController : Controller
{
    private readonly TravelGuideContext _context;

    public CitiesController(TravelGuideContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var citiesQuery = _context.Cities.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            citiesQuery = citiesQuery.Where(city => city.Name.Contains(search));
        }

        ViewData["Search"] = search;

        var cities = await citiesQuery
            .OrderBy(city => city.Name)
            .ToListAsync();

        return View(cities);
    }

    public async Task<IActionResult> Details(int id)
    {
        var city = await _context.Cities
            .Include(city => city.Attractions)
            .FirstOrDefaultAsync(city => city.Id == id);

        if (city is null)
        {
            return NotFound();
        }

        return View(city);
    }
}
