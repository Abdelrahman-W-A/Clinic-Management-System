using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.Services_Contracts;
using AutoMapper;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace Application_Layer.Services_Implementations
{
    public class ClinicService(IUnitOfWork _unitOfWork, IMapper _mapper, ICurrentUserService _currentUserService) : IClinicService
    {
        public async Task<ClinicDetailsDTO?> GetClinicAsync(
            CancellationToken ct = default)
        {
            var clinic = (await _unitOfWork
                .GetGenericRepo<Clinic>()
                .GetAllAsync(ct))
                .FirstOrDefault();

            if (clinic == null)
                return null;

            var clinicWorkingHours = (await _unitOfWork
                .GetGenericRepo<ClinicWorkingHours>()
                .GetAllAsync(ct))
                .Where(w => w.ClinicId == clinic.Id && !w.IsDeleted)
                .ToList();

            var clinicDetailsDTO = _mapper.Map<ClinicDetailsDTO>(clinic);

            clinicDetailsDTO.ClinicWorkingHours = clinicWorkingHours;

            return clinicDetailsDTO;
        }

        public async Task<int> GetClinicIdAsync(CancellationToken ct = default)
        {
            var clinic = (await _unitOfWork.GetGenericRepo<Clinic>().GetAllAsync(ct)).FirstOrDefault();
            return clinic!.Id;
        }

        public async Task<bool> UpdateClinicAsync(
            ClinicCreateOrUpdateDTO clinicCreateDTO,
            CancellationToken ct = default)
        {
            var clinic = (await _unitOfWork
                .GetGenericRepo<Clinic>()
                .GetAllAsync(ct))
                .FirstOrDefault();

            if (clinic == null)
                return false;

            if (clinicCreateDTO == null)
                return false;

            if (clinicCreateDTO.ClinicWorkingHours == null)
                return false;

            if (clinicCreateDTO.ClinicWorkingHours.Any(w => w.OpenTime >= w.CloseTime))
                return false;

            if (!IsValidEmail(clinicCreateDTO.Email) ||
                !IsValidEgyptianPhoneNumber(clinicCreateDTO.PhoneNumber))
            {
                return false;
            }

            // 1. Update the existing clinic properties
            clinic.Name = clinicCreateDTO.Name;
            clinic.LogoUrl = clinicCreateDTO.LogoUrl;
            clinic.About = clinicCreateDTO.About;
            clinic.IsClosed = clinicCreateDTO.IsClosed;
            clinic.Address = clinicCreateDTO.Address;
            clinic.PhoneNumber = clinicCreateDTO.PhoneNumber;
            clinic.Email = clinicCreateDTO.Email;

            clinic.UpdatedAt = DateTime.Now;
            clinic.UpdatedBy = _currentUserService.UserId;

            _unitOfWork.GetGenericRepo<Clinic>().Update(clinic);

            _unitOfWork.SetOriginalRowVersion(
    clinic,
    clinicCreateDTO.RowVersion);

            // 2. Get existing working hours
            var workingHoursRepo =
                _unitOfWork.GetGenericRepo<ClinicWorkingHours>();

            var existingHours = (await workingHoursRepo.GetAllAsync(ct))
                .Where(w => w.ClinicId == clinic.Id)
                .ToList();

            // 3. Update or insert each day
            foreach (var newHours in clinicCreateDTO.ClinicWorkingHours ?? Enumerable.Empty<ClinicWorkingHours>())
            {
                var existing = existingHours.FirstOrDefault(
                    x => x.DayOfWeek == newHours.DayOfWeek);

                if (existing != null)
                {
                    existing.OpenTime = newHours.OpenTime;
                    existing.CloseTime = newHours.CloseTime;
                    existing.IsDeleted = false;
                    existing.UpdatedAt = DateTime.Now;
                    existing.UpdatedBy = _currentUserService.UserId ?? 0;

                    workingHoursRepo.Update(existing);
                }
                else
                {
                    newHours.ClinicId = clinic.Id;
                    newHours.CreatedAt = DateTime.Now;
                    newHours.CreatedBy = _currentUserService.UserId ?? 0;
                    newHours.IsDeleted = false;

                    // Use your repository's Add method here.
                    workingHoursRepo.Add(newHours);
                }
            }

            return await _unitOfWork.SaveChangesAsync(ct) > 0;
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
