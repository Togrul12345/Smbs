using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(a => a.RegisterServicesFromAssemblyContaining<ApplicationAssembly>());
                return services;
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<ApplicationAssembly>();
        }
    }
}
