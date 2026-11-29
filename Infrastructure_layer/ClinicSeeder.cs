using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure_layer
{
    public static class ClinicSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Check whether a clinic already exists
            if (context.Set<Clinic>().Any())
                return;

            var clinic = new Clinic
            {
                Name = "Carewell Clinic",
                LogoUrl = "",
                About = "Welcome to Carewell Clinic. We provide professional healthcare services.",
                Address = "Cairo, Egypt",
                PhoneNumber = "01000000000",
                Email = "carewell@example.com",
                IsClosed = false,

                ClinicWorkingHours = new List<ClinicWorkingHours>
                {
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Monday,
                        OpenTime = new TimeOnly(8, 0),
                        CloseTime = new TimeOnly(18, 0)
                    },
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Tuesday,
                        OpenTime = new TimeOnly(8, 0),
                        CloseTime = new TimeOnly(18, 0)
                    },
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Wednesday,
                        OpenTime = new TimeOnly(8, 0),
                        CloseTime = new TimeOnly(18, 0)
                    },
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Thursday,
                        OpenTime = new TimeOnly(8, 0),
                        CloseTime = new TimeOnly(18, 0)
                    },
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Friday,
                        OpenTime = new TimeOnly(0, 0),
                        CloseTime = new TimeOnly(0, 0)
                    },
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Saturday,
                        OpenTime = new TimeOnly(0, 0),
                        CloseTime = new TimeOnly(0, 0)
                    },
                    new()
                    {
                        DayOfWeek = Domain_Layer.Common.DayOfWeek.Sunday,
                        OpenTime = new TimeOnly(8, 0),
                        CloseTime = new TimeOnly(18, 0)
                    }
                }
            };


            await context.Set<Clinic>().AddAsync(clinic);

            await context.SaveChangesAsync();
        }
    }

}

