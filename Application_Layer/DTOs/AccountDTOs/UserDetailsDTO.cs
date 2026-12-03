using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.AccountDTOs
{
    public class UserDetailsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public bool IsActive { get; set; }
        public byte[] RowVersion { get; set; } = default!;

        public string PhoneNumber { get; set; } = default!;
        public string CreationalDate { get; set; } = default!;
    }
}
