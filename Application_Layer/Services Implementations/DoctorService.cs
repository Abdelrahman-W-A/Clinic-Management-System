using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Implementations
{
    public class DoctorService(IUnitOfWork _unitOfWork) : IDoctorService
    {
        public async Task<bool> CreateDoctor(CreateDoctorDTO createDoctorDTO, CancellationToken ct = default)
        {
            if (createDoctorDTO == null)
                return false;

            var doctor = new Doctor()
            {
                Name = createDoctorDTO.Name,
                PhotoUrl = createDoctorDTO.PictureUrl,
                BirthDate = createDoctorDTO.BirthDate,
                ExperienceYears = createDoctorDTO.ExperienceYears,
                FieldOfStudy = createDoctorDTO.FieldOfStudy,
                Cost = createDoctorDTO.Cost,
                IsActive = createDoctorDTO.IsActive,
                PhoneNumber = createDoctorDTO.PhoneNumber,
                Email = createDoctorDTO.Email,
                DoctorWorkingHours = createDoctorDTO.DoctorWorkingHours,
                ClinicDoctors = createDoctorDTO.ClinicDoctors,
                ClinicJoiningDate = createDoctorDTO.ClinicJoiningDate,
                CreatedAt = DateTime.Now,
                CreatedBy = 1
            };

            _unitOfWork.GetGenericRepo<Doctor>().Add(doctor);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteDoctor(int id, CancellationToken ct = default)
        {
            if (id == 0)
                return false;

            var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(id, ct);
            if (doctor == null)
                return false;

            _unitOfWork.GetGenericRepo<Doctor>().Remove(doctor);
            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

        public async Task<IEnumerable<DoctorDTO>?> GetAllDoctorsAsync(int ClinicId, CancellationToken ct = default)
        {
            var clinicDoctorsId = (await _unitOfWork.GetGenericRepo<ClinicDoctors>().GetAllAsync(ct)).Where(c => c.ClinicId == ClinicId).Select(d => d.DoctorId);
            if (clinicDoctorsId == null)
                return null;

            var doctorsDTO = new List<DoctorDTO>();

            foreach (var id in clinicDoctorsId)
            {
                var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(id, ct);
                if (doctor == null)
                    return null;

                doctorsDTO.Add(new DoctorDTO
                {
                    Name = doctor.Name,
                    Code = $"DR-{doctor.Id}",
                    ImageUrl = doctor.PhotoUrl!,
                    FieldOfStudy = doctor.FieldOfStudy,
                    Experience = doctor.ExperienceYears.ToString(),
                    JoinedClinic = doctor.CreatedAt.ToShortDateString(),
                    Cost = doctor.Cost
                });
            }

            return doctorsDTO;
        }

        public async Task<DoctorDetailsDTO?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(id, ct);
            if (doctor == null)
                return null;

            var doctorWorkingTimes = (await _unitOfWork.GetGenericRepo<DoctorWorkingHours>().GetAllAsync()).Where(w => w.DoctorId == doctor.Id);

            var doctorDetailsDTO = new DoctorDetailsDTO()
            {
                Code = $"#DR-{doctor.Id}",
                Name = doctor.Name,
                About = doctor.About,
                PictureUrl = doctor.PhotoUrl!,
                BirthDate = doctor.BirthDate.ToShortDateString(),
                Age = (DateTime.Now.Year - doctor.BirthDate.Year).ToString(),
                ClinicJoiningDate = doctor.CreatedAt.ToShortDateString(),
                FieldOfStudy = doctor.FieldOfStudy,
                Cost = doctor.Cost.ToString(),
                IsActive = doctor.IsActive,
                PhoneNumber = doctor.PhoneNumber,
                Email = doctor.Email,
                WorkingHours = doctor.DoctorWorkingHours!
                                    .Select(d => new DoctorWorkingHoursDTO
                                    {
                                        DayOfWeek = d.DayOfWeek,
                                        StartTime = d.StartTime,
                                        EndTime = d.EndTime
                                    }).ToList()

            };

            return doctorDetailsDTO;
        }

        public async Task<bool> UpdateDoctor(int id, UpdateDoctorDTO updateDoctorDTO, CancellationToken ct = default)
        {
            if (id == 0 || updateDoctorDTO == null)
                return false;

            var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(id, ct);
            if (doctor == null)
                return false;
            {
                doctor.PhotoUrl = updateDoctorDTO.PictureUrl;
                doctor.Name = updateDoctorDTO.Name;
                doctor.About = updateDoctorDTO.About;
                doctor.BirthDate = updateDoctorDTO.BirthDate;
                doctor.CreatedAt = updateDoctorDTO.CreatedAt;
                doctor.FieldOfStudy = updateDoctorDTO.FieldOfStudy;
                doctor.Cost = updateDoctorDTO.Cost;
                doctor.IsActive = updateDoctorDTO.IsActive;
                doctor.PhoneNumber = updateDoctorDTO.PhoneNumber;
                doctor.Email = updateDoctorDTO.Email;
                doctor.ClinicJoiningDate = updateDoctorDTO.ClinicJoiningDate;
                doctor.UpdatedAt = DateTime.Now;
                doctor.UpdatedBy = 1; // Untill Implementing the User Module
                doctor.DoctorWorkingHours = updateDoctorDTO.WorkingHours!
                    .Select(d => new DoctorWorkingHours
                    {
                        DoctorId = doctor.Id,
                        DayOfWeek = d.DayOfWeek,
                        StartTime = d.StartTime,
                        EndTime = d.EndTime
                    }).ToList();
            }

            _unitOfWork.GetGenericRepo<Doctor>().Update(doctor);
            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }
    }
}
