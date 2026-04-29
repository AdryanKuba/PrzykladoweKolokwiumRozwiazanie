using TEMPLATEKOLOKWIUM.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IDbService, DBService>();

var app = builder.Build();


app.UseAuthorization();

app.MapControllers();

app.Run();