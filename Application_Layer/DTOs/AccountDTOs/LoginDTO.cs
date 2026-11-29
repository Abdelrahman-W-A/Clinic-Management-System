using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.AccountDTOs
{
    public class LoginDTO
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
