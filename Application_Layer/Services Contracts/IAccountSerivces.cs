using Application_Layer.DTOs.AccountDTOs;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface IAccountSerivces
    {
        public Task<int> CreateAccountAsync(CreateAccountDTO createAccountDTO, CancellationToken ct = default);
        public Task<bool> LoginAsync(LoginDTO loginDTO, CancellationToken ct = default);
        public Task<Users?> FindByEmailAsync(string email, CancellationToken ct = default);
        public Task<string> GeneratePasswordResetTokenAsync(Users user);
        public Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        public Task<UserDetailsDTO?> GetUserByIdAsync(int id, CancellationToken ct = default);
        public Task<int> UpdateAccount(int id, UpdateAccountDTO updateAccountDTO, CancellationToken ct = default);
        public Task<IEnumerable<UserDetailsDTO>?> GetAllUsersAsync(CancellationToken ct = default);

        public Task<bool> DeleteUserAsync(int id, CancellationToken ct = default);
    }
}
