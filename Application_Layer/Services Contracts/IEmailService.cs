

using Domain_Layer.Common;

namespace Application_Layer.Services_Contracts
{
    public interface IEmailService
    {
        public void SendEmail(Email email);
    }
}
