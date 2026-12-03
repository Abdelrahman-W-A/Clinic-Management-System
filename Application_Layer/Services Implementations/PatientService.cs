using Application_Layer.DTOs.PatientDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace Application_Layer.Services_Implementations
{
    public class PatientService(IUnitOfWork _unitOfWork, ICurrentUserService _currentUserService) : IPatientService
    {
        public async Task<bool> CreatePatientAsync(CreatePatientDTO patientDTO, CancellationToken ct)
        {
            if (patientDTO == null)
                return false;

            if (patientDTO.BirthDate > DateOnly.FromDateTime(DateTime.Now) || patientDTO.ClinicJoiningDate < patientDTO.BirthDate)
                return false;

            if (!IsValidEmail(patientDTO.Email))
                return false;

            if (!IsValidEgyptianPhoneNumber(patientDTO.PhoneNumber))
                return false;

            var existingPatients = await _unitOfWork.GetGenericRepo<Patient>().GetAllAsync(ct);

            foreach (var existingPatient in existingPatients)
            {
                if (existingPatient.Email.Equals(patientDTO.Email, StringComparison.OrdinalIgnoreCase) || existingPatient.PhoneNumber.Equals(patientDTO.PhoneNumber))
                {
                    return false; // Email or phone number already exists
                }
            }

            var patient = new Patient()
            {
                PhotoUrl = patientDTO.PhotoUrl,
                Name = patientDTO.Name,
                BirthDate = patientDTO.BirthDate,
                PhoneNumber = patientDTO.PhoneNumber,
                Email = patientDTO.Email.ToLower(),
                ClinicJoiningDate = patientDTO.ClinicJoiningDate,
                CreatedAt = DateTime.Now,
                CreatedBy = _currentUserService.UserId ?? 0,
                Gender = patientDTO.Gender
            };

            _unitOfWork.GetGenericRepo<Patient>().Add(patient);

            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }

        public async Task<IEnumerable<PatientDTO>?> GetAllPatientAsync(CancellationToken ct)
        {
            var patients = await _unitOfWork.GetGenericRepo<Patient>().GetAllAsync(ct);

            if (patients == null)
                return null;

            var patientsDTO = patients.Select(p => new PatientDTO
            {
                Id = p.Id,
                Name = p.Name,
                BirthDate = p.BirthDate,
                PhoneNumber = p.PhoneNumber,
                Email = p.Email,
                ClinicJoiningDate = p.ClinicJoiningDate,
                PhotoUrl = p.PhotoUrl,
                Age = DateTime.Now.Year - p.BirthDate.Year,
                Gender = p.Gender
            });

            return patientsDTO;
        }

        public async Task<PatientDTO?> GetPatientByIdAsync(int id, CancellationToken ct)
        {
            var patient = await _unitOfWork.GetGenericRepo<Patient>().GetByIdAsync(id, ct);

            if (patient == null)
                return null;

            return new PatientDTO
            {
                Id = patient.Id,
                Name = patient.Name,
                BirthDate = patient.BirthDate,
                PhoneNumber = patient.PhoneNumber,
                Email = patient.Email,
                ClinicJoiningDate = patient.ClinicJoiningDate,
                PhotoUrl = patient.PhotoUrl,
                Age = DateTime.Now.Year - patient.BirthDate.Year,
                RowVersion = patient.RowVersion,
                Gender = patient.Gender
            };
        }
        public async Task<bool> UpdatePatientAsync(int id, UpdatePatientDTO patientDTO, CancellationToken ct)
        {
            var patient = await _unitOfWork.GetGenericRepo<Patient>().GetByIdAsync(id, ct);

            if (patient == null)
                return false;

            if (!IsValidEgyptianPhoneNumber(patientDTO.PhoneNumber) || !IsValidEmail(patientDTO.Email) || patientDTO.BirthDate > DateOnly.FromDateTime(DateTime.Now) || patientDTO.ClinicJoiningDate < patientDTO.BirthDate)
                return false;

            var existingPatients = await _unitOfWork.GetGenericRepo<Patient>().GetAllAsync(ct);

            foreach (var existingPatient in existingPatients)
            {
                if (existingPatient.Id != id &&
                    (existingPatient.Email.Equals(patientDTO.Email, StringComparison.OrdinalIgnoreCase) ||
                     existingPatient.PhoneNumber.Equals(patientDTO.PhoneNumber)))
                {
                    return false;
                }
            }

            patient.PhotoUrl = patientDTO.PhotoUrl;
            patient.Name = patientDTO.Name;
            patient.BirthDate = patientDTO.BirthDate;
            patient.PhoneNumber = patientDTO.PhoneNumber;
            patient.Email = patientDTO.Email.ToLower();
            patient.ClinicJoiningDate = patientDTO.ClinicJoiningDate;
            patient.UpdatedAt = DateTime.Now;
            patient.UpdatedBy = _currentUserService.UserId;
            patient.Gender = patientDTO.Gender;

            _unitOfWork.GetGenericRepo<Patient>().Update(patient);

            _unitOfWork.SetOriginalRowVersion(
    patient,
    patientDTO.RowVersion);


            return await _unitOfWork.SaveChangesAsync(ct) > 0;
        }
        public async Task<bool> DeletePatientAsync(int id, CancellationToken ct)
        {
            var patient = await _unitOfWork.GetGenericRepo<Patient>().GetByIdAsync(id, ct);
            if (patient == null)
                return false;

            patient.IsDeleted = true;

            patient.UpdatedBy = _currentUserService.UserId;
            patient.UpdatedAt = DateTime.Now;

            _unitOfWork.GetGenericRepo<Patient>().Update(patient);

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
