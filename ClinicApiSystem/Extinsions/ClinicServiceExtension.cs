using Clinic.Domain.Entites;
using Clinic.Domain.Repositories;
using Clinic.Domain.Specifications;
using Clinic.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Service_Abstraction;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Clinic.Repostori.Data;
using Clinic.Repostori.Repositories;

namespace ClinicApiSystem.Extinsions
{
    public static class ClinicServiceExtension
    {
        public static async Task<IServiceCollection> AddClinicServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<ClinicContext>(options =>
                options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(ISpecification<>), typeof(BaseSpecification<>));
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IInvoicesService, InvoicesService>();
            services.AddScoped<IDrugService, DrugService>();




            // Identity Services


            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITokenService, TokenService>();

            services.AddIdentity<Appuser, IdentityRole>()
                           .AddEntityFrameworkStores<ClinicContext>()
                           .AddDefaultTokenProviders();

            services.AddAuthentication(Options =>
            {
                Options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                Options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })


            .AddJwtBearer(Options =>
            {
                Options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = config["JWT:Issuer"],
                    ValidAudience = config["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(config["JWT:Key"])),
                    ClockSkew = TimeSpan.Zero // No clock skew for token validation
                };

            });


            return services;
        }

    }
}
