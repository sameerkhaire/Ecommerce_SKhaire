using CoreLayer.Interface;
using InfrastructureLayer.DbContext;
using InfrastructureLayer.RepoSitory;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddTransient<DapperDbContext>();
            return services;
        }
    }
}
