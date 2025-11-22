using ConsoleApp26.DatabaseContext;
using ConsoleApp26.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AirlineDbContext dbContext = new AirlineDbContext();

            //var airlines = new Airline()
            //{
            //    Name = "EgyptAir",
            //    Contact_Person = "Ahmad Ali",
            //    Phones =" 0123456789",
            //    Address = "Cairo"
            //};
            //dbContext.Add(airlines);
            //dbContext.SaveChanges();

            var egyptair = dbContext.airlineContext.FirstOrDefault(a => a.Name == "EgyptAir");
            //var aircrafts = new Aircraft()
            //{
            //    Model = "Model01",
            //    Capacity = 180,
            //    AirlineID = egyptair.id
            //};
            //dbContext.Add(aircrafts);
            //dbContext.SaveChanges();
            //var state = dbContext.Entry(aircrafts).State;

            //var transaction = new Transaction()
            //{
            //    amount = 5000,
            //    Description = "Tickets",
            //    AirlineID = egyptair.id
            //};
            //dbContext.Add(transaction);
            //dbContext.SaveChanges();

            //var employees = dbContext.employeeContext.Where(e => e.AirlineID == e.egyptair.id).ToList();
            //foreach (var v in employees) Console.WriteLine(v);

            //var trx = dbContext.transactionContext.Where(t => t.AirlineID == egyptair.id).Select(t => new { t.id, t.Description, t.amount }).ToList();
            //foreach(var v in trx) Console.WriteLine(v);

            //var total = dbContext.airlineContext.Select(a => new { Airline = a.Name, EmployeeCount = a.employees.Count }).ToList();
            //foreach(var v in total) Console.WriteLine(v);

            //var plane = dbContext.aircraftContext.First(a => a.Model == "Model01");
            //if (plane != null) plane.Capacity = 200;
            //dbContext.SaveChanges();

            //var trx = dbContext.transactionContext.Where(t => t.Date < new DateTime(2020, 01, 01));
            //dbContext.RemoveRange(trx);
            //dbContext.SaveChanges();

            //var route = new Route()
            //{
            //    Origin = "Cairo",
            //    Destination = "Dubai",
            //    Classification = "International",
            //    Distance = "2400"
            //};
            //dbContext.Add(route);
            //dbContext.SaveChanges();

            //var a = dbContext.routeContext.First(r => r.Origin == "Cairo" && r.Destination == "Dubai");
            //var b = dbContext.aircraftContext.First(a => a.Model == "Model01");
            //var assignment = new Assignments()
            //{
            //    AircraftID = b.id,
            //    RouteID = a.id,
            //    Duration = 4,
            //    Price = 3000
            //};
            //dbContext.Add(assignment);
            //dbContext.SaveChanges();
        }
    }
}

