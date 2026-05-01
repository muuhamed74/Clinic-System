using Clinic.Domain.Entites;
using Clinic.Repostori.Data;
using Clinic.Repostori.Dataseeding;
using Clinic.Service.Hubs;
using ClinicApiSystem.Extinsions;
using ClinicApiSystem.Helpers.Mapping;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

await builder.Services.AddClinicServices(builder.Configuration);
builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<MappingProfile>(); });
builder.Services.AddSignalR();


//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.Converters.Add(
//            new JsonStringEnumConverter()
//        );
//    });





builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


var app = builder.Build();


//seeding admin and roles and doctor
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ClinicContext>();
    var userManager = services.GetRequiredService<UserManager<Appuser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await IdentitySeed.SeedUserAsync(userManager, roleManager);
    await DoctorSeed.SeedAsync(context, userManager);
}

//Hubs
app.MapHub<DoctorsHub>("/hubs/doctors");
app.MapHub<AppointmentsCreateHub>("/hubs/appointments");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");


app.UseAuthorization();

app.MapControllers();

app.Run();
