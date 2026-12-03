using Application_Layer.DTOs.AccountDTOs;
using Application_Layer.Services_Contracts;

namespace Presentation_Layer.Data
{
    public static class DbInitializer
    {
        public static async Task SeedDefaultUserAsync(IServiceProvider serviceProvider)
        {
            var accountService = serviceProvider.GetRequiredService<IAccountSerivces>();

            const string email = "default@gmail.com";

            // Check if the default user already exists
            var existingUser = await accountService.FindByEmailAsync(email);

            if (existingUser != null)
                return;

            var defaultUser = new CreateAccountDTO
            {
                Name = "Default User",
                Email = email,
                Password = "P@ssW0rd",
                IsActive = true,
                PhoneNumber = "Has No Phone Number"
            };

            var result = await accountService.CreateAccountAsync(defaultUser);

            if (result <= 0)
            {
                throw new Exception("Failed to create the default user.");
            }
        }
    }
}