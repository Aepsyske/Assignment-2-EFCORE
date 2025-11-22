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
    internal class RouteConfig : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> R)
        {
            R.ToTable("Route");
            R.HasKey(r => r.id);
            R.Property(r => r.Origin).IsRequired();
            R.Property(r => r.Destination).IsRequired();
        }
    }
}
