using Application_Layer.DTOs.ClinicDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IClinicService
    {
        public Task<bool> CreateClinicAsync(ClinicCreateOrUpdateDTO clinicCreateDTO, CancellationToken ct = default);
        public Task<bool> UpdateClinicAsync(int id, ClinicCreateOrUpdateDTO clinicCreateDTO, CancellationToken ct = default);
        public Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default);
        public Task<ClinicDetailsDTO?> GetClinicByIdAsync(int id, CancellationToken ct = default);
    }
}
