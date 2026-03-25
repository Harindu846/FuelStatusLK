using FuelStatusLK.Data;
using FuelStatusLK.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FuelStatusLK.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? district, FuelStatusLK.Models.FuelType? fuelType)
        {
            var stations = await _context.Stations
                .Include(s => s.Reports)
                .ToListAsync();

            var items = stations.Select(s =>
            {
                var latest = s.Reports
                    .OrderByDescending(r => r.CreatedAt)
                    .FirstOrDefault();

                return new StationStatusViewModel
                {
                    StationId = s.Id,
                    StationName = s.Name,
                    District = s.District,
                    Town = s.Town,
                    FuelType = latest?.FuelType,
                    Status = latest?.Status,
                    QueueLevel = latest?.QueueLevel,
                    LastUpdated = latest?.CreatedAt,

                    IsStale = latest == null || (DateTime.UtcNow - latest.CreatedAt) > TimeSpan.FromMinutes(60)
                };
            });

            if (!string.IsNullOrWhiteSpace(district))
                items = items.Where(x => x.District == district);

            if (fuelType.HasValue)
            {
                items = items.Where(x => x.FuelType.HasValue && x.FuelType.Value == fuelType.Value);
            }

            ViewBag.Districts = stations.Select(s => s.District).Distinct().OrderBy(d => d).ToList();
            ViewBag.SelectedDistrict = district;
            ViewBag.SelectedFuelType = fuelType;

            return View(items.ToList());
        }
    }
}