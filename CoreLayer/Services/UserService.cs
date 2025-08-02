using AutoMapper;
using CoreLayer.DTO;
using CoreLayer.Entites;
using CoreLayer.Enum;
using CoreLayer.Interface;
using CoreLayer.ServiceCOntract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreLayer.Services
{
    internal class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;
        private readonly IMapper _mapper;
        public UserService(IUserRepo userRepo,IMapper mapper) { _userRepo = userRepo; _mapper = mapper; }
        public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
        {
          ApplicationUser? user= await _userRepo.GetUserByEmailPassword(loginRequest.Email,loginRequest.Password);
            if (user == null) { return null; }
            var response= _mapper.Map<AuthenticationResponse>(user);
            response.Token = "token";
            response.IsSuccss = true;
            return response;
        }

        public async Task<bool?> Register(RegisterRequest registerRequest)
        {
            ApplicationUser applicationUser = new ApplicationUser() { Email=registerRequest.Email,Password=registerRequest.Password,PersonName=registerRequest.PersonName,Gender=GenderOptions.Male.ToString()};
            bool IsAdded=await _userRepo.AddUser(applicationUser);
            return IsAdded;
        }
    }
}
