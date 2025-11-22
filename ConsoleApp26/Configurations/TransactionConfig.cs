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
    internal class TransactionConfig : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> T)
        {
            T.ToTable("Transaction");
            T.HasKey(t => t.id);
            T.Property(t => t.Date).IsRequired();
            T.Property(t => t.amount).HasColumnType("decimal(10,2)");
        }
    }
}
