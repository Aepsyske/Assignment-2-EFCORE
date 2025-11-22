using ConsoleApp26.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Configurations
{
    internal class AirlineConfig : IEntityTypeConfiguration<Airline>
    {
        public void Configure(EntityTypeBuilder<Airline> A)
        {
            A.ToTable("Airline");
            A.HasKey(a => a.id);
            A.Property(a => a.Name).IsRequired().HasMaxLength(50);
            A.HasMany(a => a.employees).WithOne(e => e.airline).HasForeignKey(e => e.AirlineID).OnDelete(DeleteBehavior.Restrict);
            A.HasMany(a => a.transactions).WithOne(t => t.airline).HasForeignKey(t => t.AirlineID).OnDelete(DeleteBehavior.Restrict);
            A.HasMany(a => a.aircrafts).WithOne(a => a.airline).HasForeignKey(a => a.AirlineID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
