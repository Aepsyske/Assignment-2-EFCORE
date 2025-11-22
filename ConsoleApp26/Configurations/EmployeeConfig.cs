using ConsoleApp26.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26.Configurations
{
    internal class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> E)
        {
            var genderConverter = new EnumToStringConverter<Gender>();
            E.ToTable("Employee");
            E.HasKey(e => e.id);
            E.Property(e => e.Name).IsRequired().HasMaxLength(50);
            E.Property(e => e.Gender).HasConversion(genderConverter).HasMaxLength(1);
        }
    }
}
