using Clinic.Domain.Entites;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(Appuser user, UserManager<Appuser> userManager);

    }
}
