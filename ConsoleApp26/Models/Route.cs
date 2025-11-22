using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Models
{
    internal class Route
    {
        public int id { get; set; }
        public string? Classification { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? Distance { get; set; }
        public int AircraftID { get; set; }
        public ICollection<Aircraft> aircrafts { get; set; } = new HashSet<Aircraft>();
    }
}
