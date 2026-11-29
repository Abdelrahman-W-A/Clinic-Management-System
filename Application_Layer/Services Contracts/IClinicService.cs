using Application_Layer.DTOs.ClinicDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IClinicService
    {
        public Task<bool> UpdateClinicAsync(ClinicCreateOrUpdateDTO clinicCreateDTO, CancellationToken ct = default);
        public Task<ClinicDetailsDTO?> GetClinicAsync(CancellationToken ct = default);
        public Task<int> GetClinicIdAsync(CancellationToken ct = default);

    }
}
