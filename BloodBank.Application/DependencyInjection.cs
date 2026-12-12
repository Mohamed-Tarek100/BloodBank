using BloodBank.Application.Common.Behaviours;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Services;

namespace BloodBank.Application
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddScoped<IProfileBuilder, ProfileBuilder>();

            services.AddMediatR(options =>
            {
                options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

                options.AddOpenBehavior(typeof(ValidationBehaviour<,>));
                //options.AddOpenBehavior(typeof(CachingBehaviour<,>));

            });

            return services;
        }


    }
}
