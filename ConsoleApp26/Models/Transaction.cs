using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Models
{
    internal class Transaction
    {
        public int id { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public decimal amount { get; set; }
        public int AirlineID { get; set; }
        public Airline airline { get; set; } = null!;
    }
}
