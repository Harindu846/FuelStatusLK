using System.ComponentModel.DataAnnotations;

namespace FuelStatusLK.Models
{
    public class Report
    {
        public int Id { get; set; }

        [Required]
        public int StationId { get; set; }

        public Station? Station { get; set; }

        [Required]
        public FuelType FuelType { get; set; }

        [Required]
        public FuelStatus Status { get; set; }

        [Required]
        public QueueLevel QueueLevel { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}