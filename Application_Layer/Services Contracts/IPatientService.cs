using Application_Layer.DTOs.PatientDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IPatientService
    {
        public Task<IEnumerable<PatientDTO>?> GetAllPatientAsync(CancellationToken ct);
        public Task<bool> CreatePatientAsync(CreatePatientDTO patientDTO, CancellationToken ct);
        public Task<PatientDTO?> GetPatientByIdAsync(int id, CancellationToken ct);
        public Task<bool> UpdatePatientAsync(int id, UpdatePatientDTO patientDTO, CancellationToken ct);
        public Task<bool> DeletePatientAsync(int id, CancellationToken ct);
    }
}
