using FuelStatusLK.Models;
using Microsoft.EntityFrameworkCore;

namespace FuelStatusLK.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Station> Stations => Set<Station>();
        public DbSet<Report> Reports => Set<Report>();
        public DbSet<StationSuggestion> StationSuggestions => Set<StationSuggestion>();
    }
}