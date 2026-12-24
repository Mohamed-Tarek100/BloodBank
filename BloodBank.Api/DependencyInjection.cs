using BloodBank.Api.Hub;
using BloodBank.Api.Services;
using BloodBank.Application.Common.Interfaces;
using Microsoft.Extensions.FileProviders;

namespace BloodBank.Api
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddApi(this IServiceCollection services)
        {

            services.AddCustomProblemDetails()
                .AddIdentityInfrastructure();
            services.AddOutputCache();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
                
            });


            services.AddSignalR();

            services.AddScoped<INotificationPusherRealTime, SignalRNotificationPusher>();
            services.AddHttpContextAccessor();

            services.AddScoped<IUser, CurrentUser>();


            return services;
        }


        public static IServiceCollection AddCustomProblemDetails(this IServiceCollection services)
        {
            services.AddProblemDetails(options => options.CustomizeProblemDetails = (context) =>
            {
                context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                context.ProblemDetails.Extensions.Add("requestId", context.HttpContext.TraceIdentifier);
            });

            return services;
        }

        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUser, CurrentUser>();

            return services;
        }

        public static WebApplication UseApi(this WebApplication app)
        {
            var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadsPath),
                RequestPath = "/uploads"
            });

            return app;
        }
    }
}
