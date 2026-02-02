using Common;
using TaskManagement;

var builder = WebApplication.CreateBuilder(args);
builder
   .Services.AddTaskManagement(builder.Configuration);


var app = builder.Build();
app.UseCors(Policy.AngularApp);
app.MapControllers();


await app.RunAsync();