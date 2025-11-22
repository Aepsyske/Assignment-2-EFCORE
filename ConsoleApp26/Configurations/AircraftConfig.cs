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
    internal class AircraftConfig : IEntityTypeConfiguration<Aircraft>
    {
        public void Configure(EntityTypeBuilder<Aircraft> A)
        {
            A.ToTable("Aircraft");
            A.HasKey(a => a.id);
            A.Property(a => a.Model).IsRequired().HasMaxLength(200);
            A.HasOne(a => a.crew).WithOne(c => c.aircraft).HasForeignKey<Crew>(c => c.AircraftID).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
