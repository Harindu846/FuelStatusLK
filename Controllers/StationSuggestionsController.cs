using FuelStatusLK.Data;
using FuelStatusLK.Models;
using Microsoft.AspNetCore.Mvc;

namespace FuelStatusLK.Controllers
{
    public class StationSuggestionsController : Controller
    {
        private readonly AppDbContext _context;

        public StationSuggestionsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new StationSuggestion());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StationSuggestion suggestion)
        {
            if (!ModelState.IsValid)
                return View(suggestion);

            suggestion.CreatedAt = DateTime.UtcNow;
            suggestion.IsApproved = false;

            _context.StationSuggestions.Add(suggestion);
            _context.SaveChanges();

            return RedirectToAction(nameof(Thanks));
        }

        [HttpGet]
        public IActionResult Thanks()
        {
            return View();
        }
    }
}