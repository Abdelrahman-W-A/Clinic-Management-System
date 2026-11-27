using Domain_Layer.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class Users : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public UserType Type { get; set; } = default!;


        public IEnumerable<ClinicUsers> ClinicUsers { get; set; } = default!;

    }
}
