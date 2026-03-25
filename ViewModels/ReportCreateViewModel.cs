using FuelStatusLK.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FuelStatusLK.ViewModels
{
    public class ReportCreateViewModel
    {
        [Required]
        [Display(Name = "Fuel Station")]
        public int StationId { get; set; }

        [Required]
        public FuelType FuelType { get; set; }

        [Required]
        public FuelStatus Status { get; set; }

        [Required]
        [Display(Name = "Queue Level")]
        public QueueLevel QueueLevel { get; set; }

        // For dropdown
        public List<SelectListItem> Stations { get; set; } = new();
    }
}