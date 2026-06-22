using Backend.Models;
using Microsoft.EntityFrameworkCore;

var MyAllowedSpecificOrigins = "_myAllowedSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddCors(options =>
{
  options.AddPolicy(name: MyAllowedSpecificOrigins, policy =>
    policy.WithOrigins("*").AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors(MyAllowedSpecificOrigins);
app.MapControllers();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.Run();
