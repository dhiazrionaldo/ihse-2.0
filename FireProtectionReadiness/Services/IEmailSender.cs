using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Fire_Protection_Readiness.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
    }
}
