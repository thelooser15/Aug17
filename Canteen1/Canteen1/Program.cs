using Canteen1.Models;
using Canteen1.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Add services to the container
builder.Services.AddControllers();

// 🔹 Register DbContext with SQL Server
builder.Services.AddDbContext<CmsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("vmsDb")));

// 🔹 Enable Swagger (API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CmsContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("vmsConnection"));
});


var app = builder.Build();

// 🔹 Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
