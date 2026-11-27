using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure_layer
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        #region Tables
        public DbSet<Clinic> Clinic { get; set; }
        public DbSet<ClinicWorkingHours> ClinicWorkingHours { get; set; }
        public DbSet<Patient> Patient { get; set; }
        public DbSet<Doctor> Doctor { get; set; }
        public DbSet<DoctorWorkingHours> DoctorWorkingHours { get; set; }
        public DbSet<Reservation> Reservation { get; set; }
        public DbSet<ClinicDoctors> ClinicDoctor { get; set; }
        public DbSet<ClinicPatient> ClinicPatients { get; set; }
        public DbSet<ClinicReservation> ClinicReservations { get; set; }
        #endregion

    }
}
