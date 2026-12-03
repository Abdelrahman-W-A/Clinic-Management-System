using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.AccountDTOs
{
    public class CreateAccountDTO
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public bool IsActive { get; set; } = false;
        public string PhoneNumber { get; set; } = default!;
    }
}
