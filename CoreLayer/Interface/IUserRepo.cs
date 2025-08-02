using CoreLayer.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreLayer.Interface
{
    public interface IUserRepo
    {
        Task<bool> AddUser(ApplicationUser applicationUser);
        Task<ApplicationUser?> GetUserByEmailPassword(string? email,string? password);
    }
}
