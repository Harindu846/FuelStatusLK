using FuelStatusLK.Data;
using FuelStatusLK.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FuelStatusLK.Controllers
{
    public class StationsController : Controller
    {
        private readonly AppDbContext _context;

        public StationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // 1) Find station
            var station = await _context.Stations
                .FirstOrDefaultAsync(s => s.Id == id);

            if (station == null)
                return NotFound();

            // 2) Get last 10 reports for that station
            var reports = await _context.Reports
                .Where(r => r.StationId == id)
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .Select(r => new StationDetailsViewModel.ReportItem
                {
                    FuelType = r.FuelType,
                    Status = r.Status,
                    QueueLevel = r.QueueLevel,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            // 3) Create ViewModel for the page
            var vm = new StationDetailsViewModel
            {
                StationId = station.Id,
                StationName = station.Name,
                District = station.District,
                Town = station.Town,
                RecentReports = reports
            };

            return View(vm);
        }
    }
}