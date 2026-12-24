using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Identity.Jobs;
using BloodBank.Infrastructure.BackgroundJobs;
using BloodBank.Infrastructure.BackgroundJobs.Models;
using BloodBank.Infrastructure.Data;
using BloodBank.Infrastructure.Data.Interceptors;
using BloodBank.Infrastructure.Helper;
using BloodBank.Infrastructure.Identity;
using BloodBank.Infrastructure.Identity.Models;
using BloodBank.Infrastructure.Options;
using BloodBank.Infrastructure.Services;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BloodBank.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra(this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            ArgumentNullException.ThrowIfNull(connectionString);

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, GeoPointInterceptor>();

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseSqlServer(connectionString, sql => sql.UseNetTopologySuite());
            });

            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());


            services.AddOptions<JwtOptions>()
                .BindConfiguration("JwtSettings")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            var jwtSetting = configuration.GetSection("JwtSettings").Get<JwtOptions>();

            services.AddIdentity<AppUser, ApplicationRole>(options =>
            {
                // Configure Password Settings
                options.Password.RequiredLength = 9;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredUniqueChars = 1;
                options.SignIn.RequireConfirmedAccount = true;
                options.User.RequireUniqueEmail = true;

                options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
                options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultEmailProvider;

                // Default Lockout settings.
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

            }).AddEntityFrameworkStores<AppDbContext>()
              .AddDefaultTokenProviders()
              .AddSignInManager();


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {


                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey= true,
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    ValidIssuer = jwtSetting?.Issuer,
                    ValidAudience = jwtSetting?.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSetting!.Secret))
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken) &&
                            context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });
            


            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));
            services.AddHangfireServer(options =>
            {
                options.Queues = HangfireQueues.All;
                options.WorkerCount = 5;
            });

            services.AddHybridCache(options => options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(10), // L2, L3
                LocalCacheExpiration = TimeSpan.FromSeconds(30), // L1
            });


            services.AddScoped<IEmailBodyBuilder, EmailbodyBuilder>();
            services.AddOptions<EmailOptions>().Bind(configuration.GetSection("MailSettings")).ValidateDataAnnotations().ValidateOnStart();

            services.AddScoped<EmailSenderService>();
            services.AddScoped<IEmailNotification>(sp => sp.GetRequiredService<EmailSenderService>());
            services.AddScoped<IEmailSender>(sp => sp.GetRequiredService<EmailSenderService>());
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IEmailConfirmationEmailScheduler,HangfireConfirmationEmailScheduler>();
            services.AddScoped<ISendResetPasswordCodeScheduler,HangfireSendResetPasswordCodeSheduler>();
            services.AddScoped<ITokenService,TokenService>();
            services.AddScoped<IPermissionService,PermissionService>();
            services.AddScoped<INotificationService,NotificationService>();
            services.AddScoped<IFileStorage,LocalFileStorage>();
            services.AddSingleton(TimeProvider.System); 
            services.AddHttpContextAccessor();


            return services;
        }
    }
}
