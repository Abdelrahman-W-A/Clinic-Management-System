using Application_Layer.DTOs.ReservationDTOs;
using Application_Layer.Services_Implementations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IReservationService
    {
        public Task<IEnumerable<DoctorInformationDTO>?> GetAllDoctorsInformationAsync(CancellationToken ct = default);
        public Task<IEnumerable<ReservationInformationDTO>?> GetAllReservationsAsync(CancellationToken ct = default);

        public Task<IEnumerable<PatientReservationDTO>?> GetPatientForReservationAsync(CancellationToken ct = default);
        public Task<IEnumerable<DoctorReservationDTO>?> GetDoctorForReservationAsync(CancellationToken ct = default);
        public Task<bool> CreateReservationAsync(ReservationDTO reservationDto, CancellationToken ct = default);

        Task<IEnumerable<AvailableTimeSlotDTO>> GetAvailableTimeSlotsAsync(
                                                        int doctorId,
                                                        DateOnly appointmentDate,
                                                        CancellationToken ct = default);

        public Task<bool> UpdateReservationAsync(ReservationDTO reservationDto, CancellationToken ct = default);
        public Task<bool> DeleteReservationAsync(int reservationId, CancellationToken ct = default);

    }
}
