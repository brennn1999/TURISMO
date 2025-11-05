using Microsoft.EntityFrameworkCore;
using Turismo.API.Data;
using Turismo.API.Data.Models;
using Turismo.API.Repositories;
using Turismo.API.Services;
using Turismo.API.Repositories.Interfaces;
using Turismo.API.Repositories.Implementations;
using Turismo.API.Services.Interfaces;
using Turismo.API.Services.Implementations;




var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddDbContext<TurismoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IReservaService, ReservaService>();

// Habilitar CORS si despu�s us�s el front
builder.Services.AddCors(o => o.AddPolicy("dev", p => p
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")));



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("dev");


app.UseAuthorization();

app.MapControllers();

app.Run();
