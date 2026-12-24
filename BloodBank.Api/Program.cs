
using BloodBank.Api;
using BloodBank.Api.Hub;
using BloodBank.Application;
using BloodBank.Infrastructure;
using Hangfire;

namespace BloodBank
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddApi()
                .AddApplication()
                .AddInfra(builder.Configuration);

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
            });

            app.UseCors("AllowFrontend");
            app.UseHttpsRedirection();
           
            app.UseApi();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();
            app.MapHub<NotificationHub>("/hubs/notifications");
            app.Run();
        }
    }
}
