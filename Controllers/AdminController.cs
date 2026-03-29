using FuelStatusLK.Data;
using FuelStatusLK.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FuelStatusLK.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AdminController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        private bool IsAuthorized(string? key)
        {
            var adminKey = _config["Admin:Key"];
            return !string.IsNullOrWhiteSpace(adminKey) && key == adminKey;
        }

        [HttpGet]
        public async Task<IActionResult> Suggestions(string? key)
        {
            if (!IsAuthorized(key))
                return Unauthorized("Invalid admin key.");

            var items = await _context.StationSuggestions
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            ViewBag.Key = key;
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string? key)
        {
            if (!IsAuthorized(key))
                return Unauthorized("Invalid admin key.");

            var suggestion = await _context.StationSuggestions.FirstOrDefaultAsync(s => s.Id == id);
            if (suggestion == null)
                return NotFound();

            if (!suggestion.IsApproved)
            {
                // Create real station
                var station = new Station
                {
                    Name = suggestion.Name,
                    District = suggestion.District,
                    Town = suggestion.Town
                };

                _context.Stations.Add(station);

                // Mark suggestion approved
                suggestion.IsApproved = true;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Suggestions), new { key });
        }
    }
}