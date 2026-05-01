using Clinic.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repostori.Configurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");

            builder.HasKey(i => i.Id);

            builder.HasOne(i => i.Appointment)
                   .WithOne(a => a.Invoice)
                   .HasForeignKey<Invoice>(i => i.AppointmentId);

            builder.Property(i => i.OriginalAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.PaidAmount)
                   .HasColumnType("decimal(18,2)");
        }
    }
}
