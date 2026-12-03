using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.DTOs.ReservationDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Common;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Security.AccessControl;
using System.Text;

namespace Application_Layer.Services_Implementations
{
    public class ReservationService(IUnitOfWork _unitOfWork, ICurrentUserService _currentUserService) : IReservationService
    {
        public async Task<bool> CreateReservationAsync(ReservationDTO reservationDto, CancellationToken ct = default)
        {
            if (reservationDto == null ||
                    reservationDto.DoctorId <= 0 ||
                    reservationDto.PatientId <= 0 ||
                    reservationDto.AppointmentDate <
                        DateOnly.FromDateTime(DateTime.Today) ||
                    reservationDto.StartTime >= reservationDto.EndTime)
            {
                return false;
            }

            var existingReservations = await _unitOfWork
                .GetGenericRepo<Reservation>()
                .GetAllAsync(ct);

            var hasOverlap = existingReservations.Any(r =>
                !r.IsCancelled &&
                r.DoctorId == reservationDto.DoctorId &&
                r.AppointmentDate == reservationDto.AppointmentDate &&
                reservationDto.StartTime < r.EndTime &&
                reservationDto.EndTime > r.StartTime);

            if (hasOverlap)
                return false;

            var doctor = await _unitOfWork.GetGenericRepo<Doctor>().GetByIdAsync(reservationDto.DoctorId, ct);

            if (doctor == null)
                return false;

            var reservation = new Reservation
            {
                AppointmentDate = reservationDto.AppointmentDate,
                StartTime = reservationDto.StartTime,
                EndTime = reservationDto.EndTime,
                Notes = reservationDto.Notes,
                PatientId = reservationDto.PatientId,
                DoctorId = reservationDto.DoctorId,
                CreatedAt = DateTime.Now,
                CreatedBy = _currentUserService.UserId ?? 0,
                IsDeleted = false,
                Cost = doctor.Cost
            };

            _unitOfWork.GetGenericRepo<Reservation>().Add(reservation);

            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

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

        public async Task<IEnumerable<ReservationInformationDTO>?> GetAllReservationsAsync(CancellationToken ct = default)
        {
            var reservations = (await _unitOfWork.GetGenericRepo<Reservation>().GetAllAsync(ct)).ToList();

            var patients = (await _unitOfWork.GetGenericRepo<Patient>().GetAllAsync(ct)).ToList();
            var doctors = (await _unitOfWork.GetGenericRepo<Doctor>().GetAllAsync(ct)).ToList();

            var currentTime = TimeOnly.FromDateTime(DateTime.Now);

            var reservationInformationDtos = reservations.Select(r => new ReservationInformationDTO
            {
                Id = r.Id,
                AppointmentDate = r.AppointmentDate,
                StartTime = r.StartTime,
                EndTime = r.EndTime,
                Cost = r.Cost,
                PatientId = r.PatientId,
                Notes = r.Notes,
                IsCancelled = r.IsCancelled,
                Status = r.AppointmentDate > DateOnly.FromDateTime(DateTime.Now)
                                    ? ReservationStatus.Pending
                                    : r.AppointmentDate < DateOnly.FromDateTime(DateTime.Now)
                                        ? ReservationStatus.Completed
                                        : currentTime < r.StartTime
                                            ? ReservationStatus.Pending
                                            : currentTime >= r.EndTime
                                                ? ReservationStatus.Completed
                                                : ReservationStatus.Running,

                PatientName = patients.FirstOrDefault(p => p.Id == r.PatientId)?.Name ?? "Unknown",
                DoctorId = r.DoctorId,
                DoctorName = doctors.FirstOrDefault(d => d.Id == r.DoctorId)?.Name ?? "Unknown"
            }).ToList();

            return reservationInformationDtos;

        }

        public async Task<IEnumerable<DoctorReservationDTO>?> GetDoctorForReservationAsync(CancellationToken ct = default)
        {
            var doctors = await _unitOfWork.GetGenericRepo<Doctor>().GetAllAsync(ct);

            if (doctors == null || !doctors.Any())
                return null;

            var doctorReservationDtos = doctors.Select(d => new DoctorReservationDTO()
            {
                Id = d.Id,
                Name = d.Name
            }).ToList();

            return doctorReservationDtos;
        }

        public async Task<IEnumerable<PatientReservationDTO>?> GetPatientForReservationAsync(CancellationToken ct = default)
        {
            var patients = await _unitOfWork.GetGenericRepo<Patient>().GetAllAsync(ct);

            if (patients == null || !patients.Any())
                return null;

            var patientReservationDtos = patients.Select(p => new PatientReservationDTO()
            {
                Id = p.Id,
                Name = p.Name
            }).ToList();

            return patientReservationDtos;
        }


        public async Task<IEnumerable<AvailableTimeSlotDTO>> GetAvailableTimeSlotsAsync(
            int doctorId,
            DateOnly appointmentDate,
            CancellationToken ct = default)
        {
            var availableSlots = new List<AvailableTimeSlotDTO>();

            if (doctorId <= 0 ||
                appointmentDate < DateOnly.FromDateTime(DateTime.Today))
            {
                return availableSlots;
            }

            const int slotDurationMinutes = 30;

            // Get doctor's working hours
            var workingHours = await _unitOfWork
                .GetGenericRepo<DoctorWorkingHours>()
                .GetAllAsync(ct);

            var dayOfWeek = (Domain_Layer.Common.DayOfWeek)
                ((int)appointmentDate.DayOfWeek + 1);

            var doctorWorkingHours = workingHours
                .FirstOrDefault(w =>
                    w.DoctorId == doctorId &&
                    w.DayOfWeek == dayOfWeek);

            // Doctor does not work on this day
            if (doctorWorkingHours == null)
                return availableSlots;

            // Get existing reservations for this doctor and date
            var reservations = await _unitOfWork
                .GetGenericRepo<Reservation>()
                .GetAllAsync(ct);

            var bookedReservations = reservations
                .Where(r =>
                    r.DoctorId == doctorId &&
                    r.AppointmentDate == appointmentDate &&
                    !r.IsCancelled)
                .ToList();

            var startTime = doctorWorkingHours.StartTime;
            var endTime = doctorWorkingHours.EndTime;

            // Generate available slots
            while (startTime.AddMinutes(slotDurationMinutes) <= endTime)
            {
                var slotEndTime = startTime.AddMinutes(slotDurationMinutes);

                // Do not offer past appointments for today
                if (appointmentDate == DateOnly.FromDateTime(DateTime.Today) &&
                    startTime <= TimeOnly.FromDateTime(DateTime.Now))
                {
                    startTime = slotEndTime;
                    continue;
                }

                // Check whether this slot overlaps an existing reservation
                var isBooked = bookedReservations.Any(r =>
                    startTime < r.EndTime &&
                    slotEndTime > r.StartTime);

                if (!isBooked)
                {
                    availableSlots.Add(new AvailableTimeSlotDTO
                    {
                        StartTime = startTime,
                        EndTime = slotEndTime
                    });
                }

                startTime = slotEndTime;
            }

            return availableSlots;
        }

        public async Task<bool> UpdateReservationAsync(
    ReservationDTO reservationDto,
    CancellationToken ct = default)
        {
            if (reservationDto == null || reservationDto.Id <= 0)
                return false;

            var reservationRepo = await _unitOfWork
                .GetGenericRepo<Reservation>()
                .GetByIdAsync(reservationDto.Id, ct);

            if (reservationRepo == null)
                return false;

            if (reservationRepo.IsCancelled)
                return false; // Reservation is already cancelled

            var existingReservations = await _unitOfWork
    .GetGenericRepo<Reservation>()
    .GetAllAsync(ct);

            var hasOverlap = existingReservations.Any(r =>
                r.Id != reservationRepo.Id &&
                !r.IsCancelled &&
                r.DoctorId == reservationDto.DoctorId &&
                r.AppointmentDate == reservationDto.AppointmentDate &&
                reservationDto.StartTime < r.EndTime &&
                reservationDto.EndTime > r.StartTime);

            if (hasOverlap)
                return false;

            var now = DateTime.Now;
            var currentTime = TimeOnly.FromDateTime(now);
            var today = DateOnly.FromDateTime(now);

            // Calculate status using the existing reservation.
            var status = reservationRepo.AppointmentDate > today
                ? ReservationStatus.Pending
                : reservationRepo.AppointmentDate < today
                    ? ReservationStatus.Completed
                    : currentTime < reservationRepo.StartTime
                        ? ReservationStatus.Pending
                        : currentTime >= reservationRepo.EndTime
                            ? ReservationStatus.Completed
                            : ReservationStatus.Running;

            // Prevent updating Running or Completed reservations.
            if (status == ReservationStatus.Running ||
                status == ReservationStatus.Completed)
            {
                return false;
            }

            // Validate new values.
            if (reservationDto.DoctorId <= 0 ||
                reservationDto.PatientId <= 0 ||
                reservationDto.AppointmentDate < today ||
                reservationDto.StartTime >= reservationDto.EndTime)
            {
                return false;
            }

            var doctor = await _unitOfWork
                .GetGenericRepo<Doctor>()
                .GetByIdAsync(reservationDto.DoctorId, ct);

            if (doctor == null)
                return false;

            // Update reservation properties.
            reservationRepo.AppointmentDate = reservationDto.AppointmentDate;
            reservationRepo.StartTime = reservationDto.StartTime;
            reservationRepo.EndTime = reservationDto.EndTime;
            reservationRepo.Notes = reservationDto.Notes;
            reservationRepo.PatientId = reservationDto.PatientId;
            reservationRepo.DoctorId = reservationDto.DoctorId;
            reservationRepo.Cost = doctor.Cost;
            reservationRepo.UpdatedAt = now;
            reservationRepo.UpdatedBy = _currentUserService.UserId ?? 0;

            await _unitOfWork.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteReservationAsync(
    int reservationId,
    CancellationToken ct = default)
        {
            if (reservationId <= 0)
                return false;

            var reservation = await _unitOfWork
                .GetGenericRepo<Reservation>()
                .GetByIdAsync(reservationId, ct);

            if (reservation == null || reservation.IsCancelled)
                return false;

            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

            var status = reservation.AppointmentDate > today
                ? ReservationStatus.Pending
                : reservation.AppointmentDate < today
                    ? ReservationStatus.Completed
                    : currentTime < reservation.StartTime
                        ? ReservationStatus.Pending
                        : currentTime >= reservation.EndTime
                            ? ReservationStatus.Completed
                            : ReservationStatus.Running;

            // Only Pending reservations can be cancelled.
            if (status != ReservationStatus.Pending)
                return false;

            reservation.IsCancelled = true;
            reservation.UpdatedAt = now;
            reservation.UpdatedBy = _currentUserService.UserId ?? 0;

            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }
    }
}
