using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Common
{
    public class Email
    {
        public string To { get; set; } = default!;
        public string Subject { get; set; } = default!;
        public string Body { get; set; } = default!;
    }
}
