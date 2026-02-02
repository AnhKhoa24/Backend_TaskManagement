using Database;
using Microsoft.EntityFrameworkCore;
using Services.Behaviors;
using Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder
   .Services.AddControllers()
   .Services.AddDbContext<ApplicationDbContext>(options =>
      {
         options.UseNpgsql(
            builder.Configuration.GetConnectionString("Database")
         );
      })
   
   .AddScoped<ITask, TaskBehaviors>();


var app = builder.Build();
app.MapControllers();


await app.RunAsync();