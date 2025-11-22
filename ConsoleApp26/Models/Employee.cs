using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Models
{
    internal class Employee
    {
        public int id {  get; set; }
        public string Name { get; set; } = null!;
        public string? Qualifications { get; set; }
        public string? Address { get; set; }
        public DateOnly Birthday { get; set; }
        public Gender Gender {  get; set; }
        public string? Position { get; set; }
        public int AirlineID { get; set; }
        public Airline airline { get; set; } = null!;
    }
}
