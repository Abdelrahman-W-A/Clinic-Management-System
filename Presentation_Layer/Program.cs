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

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddAutoMapper(c => { }, typeof(ClinicCreateOrUpdateDTO).Assembly);
            builder.Services.AddAutoMapper(c => { }, typeof(ClinicInformationViewModel).Assembly);


            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<ImageService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();
            builder.Services.AddScoped<IAccountSerivces, AccountServices>();
            builder.Services.AddAutoMapper(a => a.AddProfile<AccountMappingConfigurations>());
            builder.Services.AddAutoMapper(a => a.AddProfile<UserMappingConfigurations>());
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AuthorizeFilter());
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                            .AddCookie(options =>
                            {
                                options.LoginPath = "/Information/Index";
                                options.AccessDeniedPath = "/Account/AccessDenied";
                                options.Cookie.Name = "CarewellAuth";
                                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                                options.SlidingExpiration = true;
                            });

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var context = services.GetRequiredService<ApplicationDbContext>();

                await context.Database.GetPendingMigrationsAsync();

                await context.Database.MigrateAsync();

                await ClinicSeeder.SeedAsync(context);
                await DbInitializer.SeedDefaultUserAsync(scope.ServiceProvider);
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