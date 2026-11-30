using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.DTOs.ReservationDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Implementations
{
    public class ReservationService(IUnitOfWork _unitOfWork) : IReservationService
    {
        public async Task<IEnumerable<DoctorInformationDTO>?> GetAllDoctorsInformationAsync(CancellationToken ct)
        {
            var doctors = await _unitOfWork.GetGenericRepo<Doctor>().GetAllAsync(ct);

            if (doctors == null || !doctors.Any())
                return null;

            var workingHours = await _unitOfWork
                .GetGenericRepo<DoctorWorkingHours>()
                .GetAllAsync(ct);

            var doctorsInformationDto = doctors.Select(d => new DoctorInformationDTO
            {
                Id = d.Id,
                Name = d.Name,
                Age = DateTime.Now.Year - d.BirthDate.Year,
                FieldOfStudy = d.FieldOfStudy,
                ExperienceYears = d.ExperienceYears,
                Cost = d.Cost,
                About = d.About,
                ImageUrl = d.PhotoUrl ?? "images/default-doctor.png",

                DoctorWorkingHours = workingHours
                    .Where(w => w.DoctorId == d.Id)
                    .Select(w => new DoctorWorkingHoursDTO
                    {
                        DayOfWeek = w.DayOfWeek,
                        StartTime = w.StartTime,
                        EndTime = w.EndTime
                    })
                    .ToList()
            }).ToList();

            return doctorsInformationDto;
        }
    }
}
