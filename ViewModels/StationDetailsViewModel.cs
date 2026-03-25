using FuelStatusLK.Models;

namespace FuelStatusLK.ViewModels
{
    public class StationDetailsViewModel
    {
        public int StationId { get; set; }
        public string StationName { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Town { get; set; } = string.Empty;

        public List<ReportItem> RecentReports { get; set; } = new();

        public class ReportItem
        {
            public FuelType FuelType { get; set; }
            public FuelStatus Status { get; set; }
            public QueueLevel QueueLevel { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}