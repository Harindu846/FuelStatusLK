using System.ComponentModel.DataAnnotations;

namespace FuelStatusLK.Models
{
    public class StationSuggestion
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string District { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Town { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsApproved { get; set; } = false;
    }
}