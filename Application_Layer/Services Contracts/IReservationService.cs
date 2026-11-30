using Application_Layer.DTOs.ReservationDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IReservationService
    {
        public Task<IEnumerable<DoctorInformationDTO>?> GetAllDoctorsInformationAsync(CancellationToken ct = default);
    }
}
