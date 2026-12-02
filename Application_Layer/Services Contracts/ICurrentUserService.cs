using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Services_Contracts
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? UserName { get; }

    }
}
