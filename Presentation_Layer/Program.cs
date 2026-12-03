
using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.EmailSettings;
using Application_Layer.MappingProfiles;
using Application_Layer.Services_Contracts;
using Application_Layer.Services_Implementations;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using Infrastructure_layer;
using Infrastructure_Layer.Repos;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Presentation_Layer.Data;
using Presentation_Layer.HelperMethods;
using Presentation_Layer.ViewModels;

namespace Presentation_Layer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // MVC + Global Authorization
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AuthorizeFilter());
            });

            // AutoMapper
            builder.Services.AddAutoMapper(c => { },
                typeof(ClinicCreateOrUpdateDTO).Assembly);

            builder.Services.AddAutoMapper(c => { },
                typeof(ClinicInformationViewModel).Assembly);

            builder.Services.AddAutoMapper(a =>
                a.AddProfile<AccountMappingConfigurations>());

            builder.Services.AddAutoMapper(a =>
                a.AddProfile<UserMappingConfigurations>());

            // Application Services
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IAccountSerivces, AccountServices>();

            // Helpers
            builder.Services.AddScoped<ImageService>();
            builder.Services.AddScoped<IEmailService, EmailService>();

            // Identity Password Hasher
            builder.Services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();

            // Email Settings
            builder.Services.Configure<EmailSettings>(
                builder.Configuration.GetSection("EmailSettings"));

            builder.Services.AddHttpContextAccessor();

            // Cookie Authentication
            builder.Services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Index";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.Cookie.Name = "CMS_Auth";
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });

            var app = builder.Build();

            // Database Initialization
            try
            {
                using var scope = app.Services.CreateScope();

                var services = scope.ServiceProvider;

                var context = services.GetRequiredService<ApplicationDbContext>();

                await context.Database.MigrateAsync();

                await ClinicSeeder.SeedAsync(context);

                await DbInitializer.SeedDefaultUserAsync(services);
            }
            catch (Exception ex)
            {
                app.Logger.LogCritical(
                    ex,
                    "Application startup failed during database initialization.");

                throw;
            }

            // HTTP Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Information}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
