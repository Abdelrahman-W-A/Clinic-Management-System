using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.DTOs.PatientDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Application_Layer.Services_Implementations
{
    public class DoctorService(IUnitOfWork _unitOfWork, ICurrentUserService _currentUserService) : IDoctorService
    {
        public async Task<bool> CreateDoctorAsync(CreateDoctorDTO createDoctorDTO, CancellationToken ct = default)
        {
            if (createDoctorDTO == null)
                return false;

            var clinicWorkingHours = (await _unitOfWork.GetGenericRepo<ClinicWorkingHours>().GetAllAsync(ct)).ToList();

            if (createDoctorDTO.ExperienceYears > 100 ||
                createDoctorDTO.ExperienceYears < 0 ||
                createDoctorDTO.ClinicJoiningDate > DateOnly.FromDateTime(DateTime.Now) ||
                createDoctorDTO.Cost < 0 ||
                createDoctorDTO.Cost > 5000 ||
                !IsValidEmail(createDoctorDTO.Email) ||
                !IsValidEgyptianPhoneNumber(createDoctorDTO.PhoneNumber)
                || createDoctorDTO.BirthDate > DateOnly.FromDateTime(DateTime.Now) ||
                createDoctorDTO.ClinicJoiningDate < createDoctorDTO.BirthDate ||
                createDoctorDTO.WorkingHours?.Any(w => w.StartTime >= w.EndTime) == true ||
                createDoctorDTO.WorkingHours?.Any(w => !clinicWorkingHours.Any(c => c.DayOfWeek == w.DayOfWeek && c.OpenTime <= w.StartTime && c.CloseTime >= w.EndTime)) == true)
                return false;

            var existingDoctor = (await _unitOfWork.GetGenericRepo<Doctor>().GetAllAsync(ct))
                .FirstOrDefault(d => d.Email == createDoctorDTO.Email || d.PhoneNumber == createDoctorDTO.PhoneNumber);

            if (existingDoctor != null)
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
                About = createDoctorDTO.About,
                ClinicJoiningDate = createDoctorDTO.ClinicJoiningDate,
                CreatedAt = DateTime.Now,
                CreatedBy = _currentUserService.UserId ?? 0,
                IsDeleted = false,
                Gender = createDoctorDTO.Gender
            };

            doctor.DoctorWorkingHours = createDoctorDTO.WorkingHours?
                .Select(w => new DoctorWorkingHours
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = w.DayOfWeek,
                    StartTime = w.StartTime,
                    EndTime = w.EndTime,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUserService.UserId ?? 0,
                    IsDeleted = false
                }).ToList() ?? new List<DoctorWorkingHours>();

            _unitOfWork.GetGenericRepo<Doctor>().Add(doctor);
            var result = await _unitOfWork.SaveChangesAsync(ct) > 0;

            var clinic = (await _unitOfWork.GetGenericRepo<Clinic>().GetAllAsync(ct)).FirstOrDefault();

            if (result == true)
            {
                var clinicDoctor = new ClinicDoctors()
                {
                    ClinicId = clinic!.Id,
                    DoctorId = doctor.Id,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUserService.UserId ?? 0,
                    IsDeleted = false
                };
                _unitOfWork.GetGenericRepo<ClinicDoctors>().Add(clinicDoctor);

                if (await _unitOfWork.SaveChangesAsync(ct) > 0)
                    return true;
            }
            return false;
        }

        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
        {
            if (id == 0)
                return false;

            var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(id, ct);
            if (doctor == null)
                return false;

            doctor.IsDeleted = true;
            doctor.UpdatedAt = DateTime.Now;
            doctor.UpdatedBy = _currentUserService.UserId ?? 0;


            _unitOfWork.GetGenericRepo<Doctor>().Update(doctor);

            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

        public async Task<IEnumerable<DoctorDTO>?> GetAllDoctorsAsync(
            CancellationToken ct = default)
        {
            var clinic = (await _unitOfWork.GetGenericRepo<Clinic>().GetAllAsync(ct)).FirstOrDefault();

            var clinicDoctors = await _unitOfWork
                .GetGenericRepo<ClinicDoctors>()
                .GetAllAsync(ct);

            var doctorIds = clinicDoctors
                .Where(cd => cd.ClinicId == clinic!.Id)
                .Select(cd => cd.DoctorId)
                .ToList();

            var doctors = new List<DoctorDTO>();

            foreach (var id in doctorIds)
            {
                var doctor = await _unitOfWork
                    .GetGenericRepo<Doctor>()
                    .GetByIdAsync(id, ct);

                if (doctor == null)
                    continue;

                doctors.Add(new DoctorDTO
                {
                    Id = doctor.Id,
                    Name = doctor.Name,
                    Code = $"#DR-{doctor.Id}",
                    ImageUrl = doctor.PhotoUrl ?? string.Empty,
                    FieldOfStudy = doctor.FieldOfStudy,
                    Experience = doctor.ExperienceYears.ToString(),
                    JoinedClinic = doctor.CreatedAt.ToString("dd MMM yyyy"),
                    Cost = doctor.Cost,
                    Status = doctor.IsActive
                });
            }

            return doctors;
        }

        public async Task<DoctorDetailsDTO?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(id, ct);
            if (doctor == null)
                return null;

            var doctorWorkingTimes = (await _unitOfWork.GetGenericRepo<DoctorWorkingHours>().GetAllAsync(ct)).Where(w => w.DoctorId == doctor.Id);

            var doctorDetailsDTO = new DoctorDetailsDTO()
            {
                Code = $"#DR-{doctor.Id}",
                Name = doctor.Name,
                About = doctor.About,
                PictureUrl = doctor.PhotoUrl!,
                Gender = doctor.Gender,
                BirthDate = doctor.BirthDate.ToShortDateString(),
                Age = (DateTime.Now.Year - doctor.BirthDate.Year).ToString(),
                ClinicJoiningDate = doctor.CreatedAt.ToShortDateString(),
                FieldOfStudy = doctor.FieldOfStudy,
                Cost = doctor.Cost.ToString(),
                IsActive = doctor.IsActive,
                PhoneNumber = doctor.PhoneNumber,
                Email = doctor.Email,
                WorkingHours = doctorWorkingTimes
                                    .Select(d => new DoctorWorkingHoursDTO
                                    {
                                        DayOfWeek = d.DayOfWeek,
                                        StartTime = d.StartTime,
                                        EndTime = d.EndTime
                                    }).ToList()

            };

            return doctorDetailsDTO;
        }

        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDTO updateDoctorDTO, CancellationToken ct = default)
        {
            if (id <= 0 || updateDoctorDTO == null)
                return false;

            var clinicWorkingHours = (await _unitOfWork.GetGenericRepo<ClinicWorkingHours>().GetAllAsync(ct)).ToList();

            // Validation
            if (updateDoctorDTO.ExperienceYears < 0 ||
                updateDoctorDTO.ExperienceYears > 100 ||
                updateDoctorDTO.BirthDate >= DateOnly.FromDateTime(DateTime.Today) ||
                updateDoctorDTO.ClinicJoiningDate > DateOnly.FromDateTime(DateTime.Today) ||
                updateDoctorDTO.Cost < 0 ||
                updateDoctorDTO.Cost > 5000 ||
                !IsValidEmail(updateDoctorDTO.Email) ||
                !IsValidEgyptianPhoneNumber(updateDoctorDTO.PhoneNumber) ||
                updateDoctorDTO.ClinicJoiningDate < updateDoctorDTO.BirthDate ||
                updateDoctorDTO.WorkingHours?.Any(w => w.StartTime >= w.EndTime) == true ||
                updateDoctorDTO.WorkingHours?.Any(w =>
                !clinicWorkingHours.Any(c =>
                c.DayOfWeek == w.DayOfWeek &&
                c.OpenTime <= w.StartTime &&
                c.CloseTime >= w.EndTime)) == true)
            {
                return false;
            }

            // Check duplicate email and phone number
            var existingDoctors = await _unitOfWork.GetGenericRepo<Doctor>().GetAllAsync(ct);

            var isDuplicate = existingDoctors.Any(existingDoctor =>
                existingDoctor.Id != id &&
                (
                    existingDoctor.Email.Equals(
                        updateDoctorDTO.Email.Trim(),
                        StringComparison.OrdinalIgnoreCase) ||

                    existingDoctor.PhoneNumber.Equals(
                        updateDoctorDTO.PhoneNumber.Trim())
                ));

            if (isDuplicate)
                return false;


            var doctor = await _unitOfWork
                .GetGenericRepo<Doctor>()
                .GetByIdAsync(id, ct);

            if (doctor == null)
                return false;

            // Update Doctor Information
            doctor.Name = updateDoctorDTO.Name;
            // Update the image only if a new image was uploaded.
            if (!string.IsNullOrWhiteSpace(updateDoctorDTO.PictureUrl))
            {
                doctor.PhotoUrl = updateDoctorDTO.PictureUrl;
            }
            doctor.About = updateDoctorDTO.About;
            doctor.BirthDate = updateDoctorDTO.BirthDate;
            doctor.ExperienceYears = updateDoctorDTO.ExperienceYears;
            doctor.FieldOfStudy = updateDoctorDTO.FieldOfStudy;
            doctor.Cost = updateDoctorDTO.Cost;
            doctor.IsActive = updateDoctorDTO.IsActive;
            doctor.PhoneNumber = updateDoctorDTO.PhoneNumber;
            doctor.Email = updateDoctorDTO.Email;
            doctor.ClinicJoiningDate = updateDoctorDTO.ClinicJoiningDate;
            doctor.Gender = updateDoctorDTO.Gender;

            doctor.UpdatedAt = DateTime.Now;
            doctor.UpdatedBy = _currentUserService.UserId ?? 0;

            // Update Working Hours
            var oldWorkingHours = await _unitOfWork
                .GetGenericRepo<DoctorWorkingHours>()
                .GetAllAsync(ct);

            var doctorWorkingHours = oldWorkingHours
                .Where(w => w.DoctorId == doctor.Id)
                .ToList();

            // Remove old working hours
            foreach (var hour in doctorWorkingHours)
            {
                _unitOfWork
                    .GetGenericRepo<DoctorWorkingHours>()
                    .Remove(hour);
            }

            // Add new working hours
            var newWorkingHours = updateDoctorDTO.WorkingHours?
                .Select(w => new DoctorWorkingHours
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = w.DayOfWeek,
                    StartTime = w.StartTime,
                    EndTime = w.EndTime,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUserService.UserId ?? 0,
                    IsDeleted = false
                }).ToList() ?? new List<DoctorWorkingHours>();

            foreach (var hour in newWorkingHours)
            {
                _unitOfWork
                    .GetGenericRepo<DoctorWorkingHours>()
                    .Add(hour);
            }

            _unitOfWork.GetGenericRepo<Doctor>().Update(doctor);

            _unitOfWork.SetOriginalRowVersion(
    doctor,
    updateDoctorDTO.RowVersion);


            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

        public async Task<UpdateDoctorDTO?> GetDoctorForUpdateAsync(
                                                                    int id,
                                                                    CancellationToken ct = default)
        {
            var doctor = await _unitOfWork
                .GetGenericRepo<Doctor>()
                .GetByIdAsync(id, ct);

            if (doctor == null)
                return null;

            var workingHours = await _unitOfWork
                .GetGenericRepo<DoctorWorkingHours>()
                .GetAllAsync(ct);

            return new UpdateDoctorDTO
            {
                Name = doctor.Name,
                PictureUrl = doctor.PhotoUrl,
                About = doctor.About,
                BirthDate = doctor.BirthDate,
                ExperienceYears = doctor.ExperienceYears,
                FieldOfStudy = doctor.FieldOfStudy,
                Cost = doctor.Cost,
                IsActive = doctor.IsActive,
                PhoneNumber = doctor.PhoneNumber,
                Email = doctor.Email,
                ClinicJoiningDate = doctor.ClinicJoiningDate,
                RowVersion = doctor.RowVersion,
                Gender = doctor.Gender,

                WorkingHours = workingHours
                    .Where(w => w.DoctorId == doctor.Id)
                    .Select(w => new DoctorWorkingHoursDTO
                    {
                        DayOfWeek = w.DayOfWeek,
                        StartTime = w.StartTime,
                        EndTime = w.EndTime
                    })
                    .ToList()
            };
        }

        #region Helping Methods
        private static bool IsValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return address.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }

        private static bool IsValidEgyptianPhoneNumber(string phone)
        {
            return Regex.IsMatch(phone ?? "", @"^01[0125][0-9]{8}$");
        }
        #endregion
    }
}