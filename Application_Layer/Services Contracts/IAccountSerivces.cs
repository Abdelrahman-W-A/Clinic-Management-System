using Application_Layer.DTOs.AccountDTOs;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IAccountSerivces
    {
        public Task<int> CreateAccountAsync(CreateAccountDTO createAccountDTO);
        public Task<bool> LoginAsync(LoginDTO loginDTO);
        public Task<Users?> FindByEmailAsync(string email);
        public Task<string> GeneratePasswordResetTokenAsync(Users user);
        public Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        public Task<UserDetailsDTO?> GetUserByIdAsync(int id);
        public Task<int> UpdateAccount(int id, UpdateAccountDTO updateAccountDTO);
        public Task<IEnumerable<UserDetailsDTO>?> GetAllUsersAsync();

        public Task<bool> DeleteUserAsync(int id, CancellationToken ct);
    }
}
