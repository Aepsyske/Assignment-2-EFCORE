using ConsoleApp26.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.DatabaseContext
{
    internal class AirlineDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Airline;Trusted_Connection=true;TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Airline> airlineContext { get; set; }
        public DbSet<Employee> employeeContext { get; set; }
        public DbSet<Aircraft> aircraftContext { get; set; }
        public DbSet<Route> routeContext { get; set; }
        public DbSet<Transaction> transactionContext { get; set; }
        public DbSet<Crew> crewContext { get; set; }
        public DbSet<Assignments> assignmetnsContext { get; set; }
    }
}
