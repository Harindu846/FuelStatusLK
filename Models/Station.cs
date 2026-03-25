using System.ComponentModel.DataAnnotations;

namespace FuelStatusLK.Models
{
    public class Station
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string District { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Town { get; set; } = string.Empty;

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}