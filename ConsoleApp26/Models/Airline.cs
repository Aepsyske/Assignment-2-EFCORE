using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Models
{
    internal class Airline
    {
        public int id {  get; set; }
        public string Name { get; set; } = null!;
        public string? Contact_Person { get; set; }
        public string? Address { get; set; }
        public string? Phones { get; set; }
        [InverseProperty(nameof(Employee.airline))]
        public ICollection<Employee> employees { get; set; } = new HashSet<Employee>();
        [InverseProperty(nameof(Transaction.airline))]
        public ICollection<Transaction> transactions { get; set; } = new HashSet<Transaction>();
        [InverseProperty(nameof(Aircraft.airline))]
        public ICollection<Aircraft> aircrafts { get; set; } = new HashSet<Aircraft>();

    }
}
