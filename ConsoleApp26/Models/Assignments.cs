using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp26.Models
{
    internal class Assignments
    {
        public int Num_Of_Passengers { get; set; }
        public decimal Price { get; set; }
        public DateTime Arrival { get; set; }
        public DateTime Departure { get; set; }
        public decimal Duration { get; set; }
        [Key]
        [ForeignKey(nameof(Aircraft))]
        public int AircraftID { get; set; }
        public Aircraft Aircraft { get; set; } = null!;

        [ForeignKey(nameof(Route))]
        public int RouteID { get; set; }
        public Route Route { get; set; } = null!;
    }
}
