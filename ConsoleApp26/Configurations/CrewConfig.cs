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
    internal class CrewConfig : IEntityTypeConfiguration<Crew>
    {
        public void Configure(EntityTypeBuilder<Crew> C)
        {
            C.ToTable("Crew");
        }
    }
}
