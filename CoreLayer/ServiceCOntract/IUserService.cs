using CoreLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreLayer.ServiceCOntract
{
    public interface IUserService
    {
        Task<AuthenticationResponse?> Login(LoginRequest loginRequest);
        Task<bool?> Register(RegisterRequest registerRequest);
    }
}
