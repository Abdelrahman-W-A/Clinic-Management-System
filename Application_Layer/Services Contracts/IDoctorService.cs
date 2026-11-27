using Application_Layer.DTOs.DoctorDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IDoctorService
    {
        public Task<DoctorDetailsDTO?> GetDoctorByIdAsync(int id, CancellationToken ct = default);
        public Task<IEnumerable<DoctorDTO>?> GetAllDoctorsAsync(int clinicId, CancellationToken ct = default);
        public Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDTO updateDoctorDTO, CancellationToken ct = default);
        public Task<bool> CreateDoctorAsync(CreateDoctorDTO createDoctorDTO, CancellationToken ct = default);
        public Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default);
        Task<UpdateDoctorDTO?> GetDoctorForUpdateAsync(int id, CancellationToken ct = default);
    }
}
