using Common;
using Database;
using Microsoft.EntityFrameworkCore;
using Services.Behaviors;
using Services.Interfaces;

namespace TaskManagement;

public static class DependencyInjection
{
   public static IServiceCollection AddTaskManagement(
      this IServiceCollection services,
      IConfiguration configuration)
   {
      services.AddControllers();
      services
         .AddDatabase(configuration)
         .AddScoped<ITask, TaskBehaviors>()
         .AddCors(configuration);

      return services;
   }

   private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
   {
      string? connectionString = configuration.GetConnectionString("Database");

      services.AddDbContext<ApplicationDbContext>(options =>
      {
         options.UseNpgsql(connectionString);
      });

      return services;
   }

   private static IServiceCollection AddCors(this IServiceCollection services, IConfiguration configuration)
   {
      var angularOrigins = configuration.GetSection("Cors:AngularApp").Get<string[]>();

      services.AddCors(options =>
      {
         options.AddPolicy(Policy.AngularApp, policy =>
             policy.WithOrigins(angularOrigins!)
                   .AllowAnyHeader()
                   .AllowAnyMethod());
      });

      return services;
   }
}