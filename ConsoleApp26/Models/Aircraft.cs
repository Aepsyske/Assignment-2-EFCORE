using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Models
{
    internal class Aircraft
    {
        public int id {  get; set; }
        public string Model { get; set; } = null!;
        public int Capacity { get; set; }
        [InverseProperty(nameof(Airline.aircrafts))]
        public int AirlineID { get; set; }
        public Airline airline { get; set; } = null!;
        [InverseProperty(nameof(Crew.aircraft))]
        public Crew crew { get; set; } = null!;
        [InverseProperty(nameof(Route.aircrafts))]
        public int RouteID { get; set; }
        public ICollection<Route> routes { get; set; } = new HashSet<Route>();
    }
}
