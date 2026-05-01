using Clinic.Domain.Entites;
using Clinic.Repostori.Data;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repostori.Dataseeding
{
    public static class DoctorSeed
    {
        public static async Task SeedAsync(
        ClinicContext context,
        UserManager<Appuser> userManager)
        {
            if (context.Doctors.Any())
                return;

            var adminUser = await userManager.FindByEmailAsync("CodeCast_admin@example.com");

            if (adminUser == null)
                throw new Exception("Admin user not found for Doctor seeding");

            var doctor = DoctorFactory.Create(adminUser.Id);

            await context.Doctors.AddAsync(doctor);
            await context.SaveChangesAsync();
        }
    }
}
