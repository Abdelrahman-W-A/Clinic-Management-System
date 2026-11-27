using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.Services_Contracts;
using AutoMapper;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Implementations
{
    public class ClinicService(IUnitOfWork _unitOfWork, IMapper _mapper) : IClinicService
    {
        public async Task<ClinicDetailsDTO?> GetClinicByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _unitOfWork.GetGenericRepo<Clinic>().GetByIdAsync(id, ct);
            var clinicWorkingHours = (await _unitOfWork.GetGenericRepo<ClinicWorkingHours>().GetAllAsync(ct)).Where(w => w.ClinicId == id);
            if (clinic != null)
            {
                var clinicDetailsDTO = _mapper.Map<Clinic, ClinicDetailsDTO>(clinic);
                clinicDetailsDTO.ClinicWorkingHours = clinicWorkingHours;
                return clinicDetailsDTO;
            }
            else
                return null;
        }

        public async Task<bool> CreateClinicAsync(ClinicCreateOrUpdateDTO clinicCreateOrUpdateDTO, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<ClinicCreateOrUpdateDTO, Clinic>(clinicCreateOrUpdateDTO);
            _unitOfWork.GetGenericRepo<Clinic>().Add(clinic);
            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }
        public async Task<bool> UpdateClinicAsync(int id, ClinicCreateOrUpdateDTO clinicCreateDTO, CancellationToken ct = default)
        {
            var clinic = await _unitOfWork.GetGenericRepo<Clinic>().GetByIdAsync(id, ct);
            if (clinic == null)
                return false;
            else
            {
                var clinicCreateOrUpdateDTO = _mapper.Map<Clinic, ClinicCreateOrUpdateDTO>(clinic);
                var clinicUpdated = _mapper.Map<ClinicCreateOrUpdateDTO, Clinic>(clinicCreateOrUpdateDTO);
                _unitOfWork.GetGenericRepo<Clinic>().Update(clinicUpdated);
                return await _unitOfWork.SaveChangesAsync(ct) > 0;
            }
        }

        public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _unitOfWork.GetGenericRepo<Clinic>().GetByIdAsync(id, ct);
            if (clinic == null)
                return false;
            else
            {
                _unitOfWork.GetGenericRepo<Clinic>().Remove(clinic);
                return await _unitOfWork.SaveChangesAsync(ct) > 0;
            }
        }
    }
}
