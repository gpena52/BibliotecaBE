using BibliotecaBE.Aplication.Interfaces;
using BibliotecaBE.Aplication.Services;
using BibliotecaBE.Domain.Entities;
using BibliotecaBE.Infraestructure.Persistence;
using BibliotecaBE.Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// DbContext
//builder.Services.AddDbContext<BibliotecaDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("BibliotecaConnection")));

// Repositorios
builder.Services.AddScoped<IGenericRepository<Usuario>, GenericRepository<Usuario>>();
builder.Services.AddScoped<IGenericRepository<Libro>, GenericRepository<Libro>>();
builder.Services.AddScoped<IGenericRepository<Reserva>, GenericRepository<Reserva>>();

// Servicios
builder.Services.AddScoped<IUsuarioService, IUsuarioService>();
builder.Services.AddScoped<ILibroService, ILibroService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
