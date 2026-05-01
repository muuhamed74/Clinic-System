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
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.ToTable("Doctors");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.FullName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(d => d.Specialization)
                   .HasMaxLength(100);



            builder.Property(d => d.UserId)
              .IsRequired();

            builder.HasIndex(d => d.UserId)
                   .IsUnique();

        }
    }
}
