using Application_Layer.DTOs.AccountDTOs;
using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.Services_Contracts;
using AutoMapper;
using Domain_Layer.Contracts;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace Application_Layer.Services_Implementations
{
    public class AccountServices(IUnitOfWork unitOfWork, IMapper accountMappingConfigurations, Microsoft.AspNetCore.Identity.IPasswordHasher<Users> passwordHasher, ICurrentUserService _currentUserService) : IAccountSerivces
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _accountMappingConfigurations = accountMappingConfigurations;
        private readonly Microsoft.AspNetCore.Identity.IPasswordHasher<Users> _passwordHasher = passwordHasher;

        // In-memory token store for password resets. Key: email, Value: token
        private static readonly ConcurrentDictionary<string, string> _resetTokens = new();

        public async Task<int> CreateAccountAsync(CreateAccountDTO createAccountDTO, CancellationToken ct = default)
        {
            if (createAccountDTO == null)
            {
                return 0; // Invalid input (null DTO)
            }

            var users = await _unitOfWork.GetGenericRepo<Users>().GetAllAsync(ct);

            foreach (var u in users)
            {
                if (u.Email.ToLower() == createAccountDTO.Email.ToLower() || u.PhoneNumber == createAccountDTO.PhoneNumber || !IsValidEmail(createAccountDTO.Email) || !IsValidEgyptianPhoneNumber(createAccountDTO.PhoneNumber) || !IsValidEmail(createAccountDTO.Email))
                {
                    return -2; // Email or phone number already exists
                }
            }

            var user = _accountMappingConfigurations.Map<CreateAccountDTO, Users>(createAccountDTO);
            user.Password = _passwordHasher.HashPassword(user, createAccountDTO.Password);
            user.CreatedAt = DateTime.Now;
            user.CreatedBy = 0;
            user.UpdatedAt = DateTime.MinValue;
            user.Email = createAccountDTO.Email.ToLower();
            user.PhoneNumber = createAccountDTO.PhoneNumber;

            _unitOfWork.GetGenericRepo<Users>().Add(user);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result;
        }

        public async Task<Users?> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            var users = await _unitOfWork.GetGenericRepo<Users>().GetAllAsync(ct);
            var user = users.FirstOrDefault(u => u.Email == email);
            return user;
        }

        public async Task<bool> LoginAsync(LoginDTO loginDTO, CancellationToken ct = default)
        {
            if (loginDTO == null) return false;

            var users = await _unitOfWork.GetGenericRepo<Users>().GetAllAsync(ct);

            foreach (var u in users)
            {
                if (u.Email == loginDTO.Email.ToLower())
                {
                    var result = _passwordHasher.VerifyHashedPassword(u, u.Password, loginDTO.Password);
                    if (u.IsActive == false)
                        return false;
                    else
                        return result == PasswordVerificationResult.Success;
                }
            }

            return false;
        }

        public Task<string> GeneratePasswordResetTokenAsync(Users user)
        {
            if (user == null) return Task.FromResult<string>(null!);
            var token = Guid.NewGuid().ToString("N");
            _resetTokens.AddOrUpdate(user.Email, token, (k, v) => token);
            return Task.FromResult(token);
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
                return false;

            if (!_resetTokens.TryGetValue(email, out var storedToken))
                return false;

            if (storedToken != token)
                return false;

            var user = await FindByEmailAsync(email);
            if (user == null) return false;

            user.Password = _passwordHasher.HashPassword(user, newPassword);
            _resetTokens.TryRemove(email, out _);

            _unitOfWork.GetGenericRepo<Users>().Update(user);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<UserDetailsDTO?> GetUserByIdAsync(int id, CancellationToken ct = default)
        {
            var user = await _unitOfWork.GetGenericRepo<Users>().GetByIdAsync(id, ct);
            if (user == null) return null;

            if (user.Email == "default@gmail.com")
                return null;

            var userDetailsDTO = new UserDetailsDTO()
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive,
                RowVersion = user.RowVersion,
                PhoneNumber = user.PhoneNumber,
                CreationalDate = user.CreatedAt.ToString("dd MMM yyyy")
            };

            return userDetailsDTO;
        }

        public async Task<int> UpdateAccount(int id, UpdateAccountDTO updateAccountDTO, CancellationToken ct)
        {
            if (updateAccountDTO == null) return -1;

            if (string.IsNullOrWhiteSpace(updateAccountDTO.Email) ||
    string.IsNullOrWhiteSpace(updateAccountDTO.PhoneNumber) ||
    string.IsNullOrWhiteSpace(updateAccountDTO.Name))
                return -1;

            var user = await _unitOfWork.GetGenericRepo<Users>().GetByIdAsync(id, ct);
            if (user == null) return -1;

            if (user.Email.ToLower() == "default@gmail.com")
                return -1;

            // Check duplicate email, excluding the current user
            var existingUsers = await _unitOfWork.GetGenericRepo<Users>().GetAllAsync(ct);

            // Check duplicate email, excluding current user
            var isEmailDuplicated = existingUsers.Any(existingUser =>
                existingUser != null &&
                existingUser.Id != id &&
                !string.IsNullOrWhiteSpace(existingUser.Email) &&
                existingUser.Email.Equals(
                    updateAccountDTO.Email.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            // Check duplicate phone, excluding current user
            var isPhoneDuplicated = existingUsers.Any(existingUser =>
                existingUser != null &&
                existingUser.Id != id &&
                !string.IsNullOrWhiteSpace(existingUser.PhoneNumber) &&
                existingUser.PhoneNumber.Equals(
                    updateAccountDTO.PhoneNumber.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (isEmailDuplicated)
                return -1;

            if (isPhoneDuplicated)
                return -1;

            if (!IsValidEmail(updateAccountDTO.Email) || !IsValidEgyptianPhoneNumber(updateAccountDTO.PhoneNumber))
                return -1;

            user.Name = updateAccountDTO.Name;
            user.Email = updateAccountDTO.Email.ToLower();
            user.IsActive = updateAccountDTO.IsActive;
            user.UpdatedAt = DateTime.Now;
            user.UpdatedBy = _currentUserService.UserId;
            user.PhoneNumber = updateAccountDTO.PhoneNumber;

            _unitOfWork.GetGenericRepo<Users>().Update(user);

            _unitOfWork.SetOriginalRowVersion(
    user,
    updateAccountDTO.RowVersion);


            int result = await _unitOfWork.SaveChangesAsync(ct);

            return result;
        }

        public async Task<IEnumerable<UserDetailsDTO>?> GetAllUsersAsync(CancellationToken ct = default)
        {
            var users = await _unitOfWork.GetGenericRepo<Users>().GetAllAsync(ct);
            if (users == null) return null;

            var UserDTO = users.Select(f => new UserDetailsDTO()
            {
                Id = f.Id,
                Name = f.Name,
                Email = f.Email,
                IsActive = f.IsActive,
                CreationalDate = f.CreatedAt.ToString("dd MMM yyyy")
            });

            return UserDTO;
        }

        public async Task<bool> DeleteUserAsync(int id, CancellationToken ct)
        {
            var user = await _unitOfWork.GetGenericRepo<Users>().GetByIdAsync(id);

            if (user == null)
                return false;

            if (user.Email == "default@gmail.com")
                return false;

            user.IsDeleted = true;
            user.IsActive = false;

            user.UpdatedAt = DateTime.Now;
            user.UpdatedBy = _currentUserService.UserId;

            _unitOfWork.GetGenericRepo<Users>().Update(user);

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
