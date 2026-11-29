using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.Services_Contracts;
using Application_Layer.Services_Implementations;
using Domain_Layer.Contracts;
using Infrastructure_layer;
using Infrastructure_Layer.Repos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation_Layer.HelperMethods;
using Presentation_Layer.ViewModels;

namespace Presentation_Layer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddAutoMapper(c => { }, typeof(ClinicCreateOrUpdateDTO).Assembly);
            builder.Services.AddAutoMapper(c => { }, typeof(ClinicInformationViewModel).Assembly);


            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<ImageService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var context = services.GetRequiredService<ApplicationDbContext>();

                await context.Database.GetPendingMigrationsAsync();

                await context.Database.MigrateAsync();

                await ClinicSeeder.SeedAsync(context);
            }


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Clinic}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}