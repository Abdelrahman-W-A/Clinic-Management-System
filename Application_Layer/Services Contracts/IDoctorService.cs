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
        public Task<bool> UpdateDoctor(int id, UpdateDoctorDTO updateDoctorDTO, CancellationToken ct = default);
        public Task<bool> CreateDoctor(CreateDoctorDTO createDoctorDTO, CancellationToken ct = default);
        public Task<bool> DeleteDoctor(int id, CancellationToken ct = default);
    }
}
