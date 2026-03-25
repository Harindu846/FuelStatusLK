using FuelStatusLK.Models;

namespace FuelStatusLK.ViewModels
{
    public class StationStatusViewModel
    {
        public int StationId { get; set; }
        public string StationName { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Town { get; set; } = string.Empty;

        public FuelType? FuelType { get; set; }
        public FuelStatus? Status { get; set; }
        public QueueLevel? QueueLevel { get; set; }
        public DateTime? LastUpdated { get; set; }
        public bool IsStale { get; set; }
    }
}