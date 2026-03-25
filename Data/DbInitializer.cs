using FuelStatusLK.Models;

namespace FuelStatusLK.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // If stations already exist, do nothing.
            if (context.Stations.Any())
                return;

            var stations = new List<Station>
            {
                new Station { Name = "IOC Station - Colombo 03", District = "Colombo", Town = "Colombo 03" },
                new Station { Name = "CPC Station - Maharagama", District = "Colombo", Town = "Maharagama" },
                new Station { Name = "IOC Station - Kandy Town", District = "Kandy", Town = "Kandy" },
                new Station { Name = "CPC Station - Kurunegala", District = "Kurunegala", Town = "Kurunegala" },
                new Station { Name = "IOC Station - Galle", District = "Galle", Town = "Galle" }
            };

            context.Stations.AddRange(stations);
            context.SaveChanges();
        }
    }
}