using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.UsersDTOs
{
    public class UserDTO
    {
        public string ProfileImage { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public string PasswordHash { get; set; } = default!;
    }
}
