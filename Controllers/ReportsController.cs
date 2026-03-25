using FuelStatusLK.Data;
using FuelStatusLK.Models;
using FuelStatusLK.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace FuelStatusLK.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new ReportCreateViewModel
            {
                Stations = await _context.Stations
                    .OrderBy(s => s.Name)
                    .Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.Name} - {s.Town}"
                    })
                    .ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReportCreateViewModel vm)
        {
            var lastSubmitString = HttpContext.Session.GetString("LastReportSubmitUtc");

            if (DateTime.TryParse(lastSubmitString, out var lastSubmitUtc))
            {
                var secondsSinceLast = (DateTime.UtcNow - lastSubmitUtc).TotalSeconds;
                if (secondsSinceLast < 120) // 2 minutes
                {
                    ModelState.AddModelError(string.Empty, "Please wait 2 minutes before submitting another report.");

                    // reload dropdown options
                    vm.Stations = await _context.Stations
                        .OrderBy(s => s.Name)
                        .Select(s => new SelectListItem
                        {
                            Value = s.Id.ToString(),
                            Text = $"{s.Name} - {s.Town}"
                        })
                        .ToListAsync();

                    return View(vm);
                }
            }

            var previousSubmitString = HttpContext.Session.GetString("LastReportSubmitUtc");

            if (DateTime.TryParse(previousSubmitString, out var previousSubmitUtc))
            {
                if ((DateTime.UtcNow - previousSubmitUtc) < TimeSpan.FromMinutes(2))
                {
                    ModelState.AddModelError(string.Empty, "Please wait 2 minutes before submitting another report.");

                    // reload station dropdown (because we return the same view)
                    vm.Stations = await _context.Stations
                        .OrderBy(s => s.Name)
                        .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                        {
                            Value = s.Id.ToString(),
                            Text = $"{s.Name} - {s.Town}"
                        })
                        .ToListAsync();

                    return View(vm);
                }
            }

            if (!ModelState.IsValid)
            {
                // reload dropdown options
                vm.Stations = await _context.Stations
                    .OrderBy(s => s.Name)
                    .Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.Name} - {s.Town}"
                    })
                    .ToListAsync();

                return View(vm);
            }

            var report = new Report
            {
                StationId = vm.StationId,
                FuelType = vm.FuelType,
                Status = vm.Status,
                QueueLevel = vm.QueueLevel,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("LastReportSubmitUtc", DateTime.UtcNow.ToString("O"));

            return RedirectToAction("Index", "Home");
        }
    }
}