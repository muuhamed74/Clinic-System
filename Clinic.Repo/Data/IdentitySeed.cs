using Clinic.Domain.Entites;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repostori.Data
{
    public class IdentitySeed
    {
        public static async Task SeedUserAsync(UserManager<Appuser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var roles = new[] { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (!userManager.Users.Any())
            {
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }




                var newuser = new Appuser()
                {
                    UserName = "Doctor1_System_admin",
                    Email = "CodeCast_admin@example.com"
                };
                var result = await userManager.CreateAsync(newuser, "Clinic1234@admin");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newuser, "Admin");
                }


                var normalUser = new Appuser()
                {
                    UserName = "Doctor_System_User",
                    Email = "CodeCast_user@example.com" 
                };

                var userResult = await userManager.CreateAsync(normalUser, "Clinic1234@user");

                if (userResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(normalUser, "User");
                }
            }
        }
    }
}
