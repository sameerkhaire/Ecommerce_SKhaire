using CoreLayer.Entites;
using CoreLayer.Enum;
using CoreLayer.Interface;
using Dapper;
using InfrastructureLayer.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.RepoSitory
{
    public class UserRepo : IUserRepo
    {
        private readonly DapperDbContext _dapperDbContext;
        public UserRepo(DapperDbContext dapperDbContext) { _dapperDbContext = dapperDbContext; }
        public async Task<bool> AddUser(ApplicationUser applicationUser)
        {
            applicationUser.UserId=Guid.NewGuid();
            string query = "INSERT INTO public.\"Users\"(\"UserId\",\"Email\",\"PersonName\",\"Gender\",\"Password\")VALUES(@UserId,@Email,@PersonName,@Gender,@Password)";
           int rowsAffected= await _dapperDbContext.DbConnection.ExecuteAsync(query,applicationUser);
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<ApplicationUser?> GetUserByEmailPassword(string? email, string? password)
        {
      string query = "SELECT * FROM public.\"Users\"WHERE\"Email\"=@email AND \"Password\"=@password";
            var parameter = new { Email = email, Password = password };
            ApplicationUser? user = await _dapperDbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameter);

            return user == null ? null : user;
        }
    }
}
