using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp26.Models
{
    internal class Crew
    {
        [Key]               
        [ForeignKey(nameof(Aircraft))]   
        public int AircraftID { get; set; }
        public Aircraft aircraft { get; set; } = null!;
        public string? Maj_Pilot { get; set; }
        public string? Assis_Pilot { get; set; }
        public string? Host1 { get; set; }
        public string? Host2 { get; set; }
    }
}
