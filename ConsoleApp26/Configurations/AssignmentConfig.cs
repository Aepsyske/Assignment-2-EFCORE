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
    internal class AssignmentConfig : IEntityTypeConfiguration<Assignments>
    {
        public void Configure(EntityTypeBuilder<Assignments> A)
        {
            A.ToTable("AirCraft_Route_Assignments");
            A.Property(a => a.Price).HasColumnType("decimal(10,2)");
        }
    }
}
