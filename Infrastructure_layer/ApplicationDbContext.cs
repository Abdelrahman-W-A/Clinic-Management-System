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
        public DbSet<Users> Users { get; set; }
        public DbSet<ClinicUsers> ClinicUsers { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Clinic>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<ClinicWorkingHours>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Patient>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Doctor>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<DoctorWorkingHours>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Reservation>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<ClinicDoctors>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<ClinicPatient>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<ClinicReservation>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Users>()
                .HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<ClinicUsers>()
                .HasQueryFilter(x => !x.IsDeleted);

        }

    }
}
