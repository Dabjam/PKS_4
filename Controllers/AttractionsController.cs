using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PKS_4.Data;

namespace PKS_4.Controllers;

public class AttractionsController : Controller
{
    private readonly TravelGuideContext _context;

    public AttractionsController(TravelGuideContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(int id)
    {
        var attraction = await _context.Attractions
            .Include(item => item.City)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (attraction is null)
        {
            return NotFound();
        }

        return View(attraction);
    }
}
