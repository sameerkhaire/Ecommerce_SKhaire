using CoreLayer.ServiceCOntract;
using CoreLayer.Services;
using CoreLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddValidatorsFromAssemblyContaining<LoginValidator>();
            return services;
        }
    }
}
