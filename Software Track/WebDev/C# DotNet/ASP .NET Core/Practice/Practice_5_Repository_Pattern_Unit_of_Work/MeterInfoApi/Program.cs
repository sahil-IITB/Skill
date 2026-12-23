using MeterInfoApi.Data;
using MeterInfoApi.Repositories;
using MeterInfoApi.Repositories.Interfaces;
using MeterInfoApi.UnitOfWork;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(IMeterInfoRepository), typeof(MeterInfoRepository));
builder.Services.AddScoped(typeof(ICommandLogRepository), typeof(CommandLogRepository));
builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
