using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using FluentValidation;
using System.Reflection;
using System.Text;

namespace BloodBank.Application
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddMediatR(options =>
            {
                options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

                options.AddOpenBehavior(typeof(ValidationBehaviour<,>));
                //options.AddOpenBehavior(typeof(CachingBehaviour<,>));

            });


        }


    }
}
