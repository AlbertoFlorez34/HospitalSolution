using Hospital.Application.Ports;
using Hospital.Application.UseCases.ConsultarHistoriaClinica;
using Hospital.Application.UseCases.CrearDoctor;
using Hospital.Application.UseCases.CrearEspecialidad;
using Hospital.Application.UseCases.CrearHistoriaClinica;
using Hospital.Application.UseCases.CrearPaciente;
using Hospital.Infrastructure.Identity;
using Hospital.Infrastructure.Persistence;
using Hospital.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HospitalDb")));

builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<ICitaRepository, CitaRepository>();
builder.Services.AddScoped<CrearPacienteUseCase>();


builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();


builder.Services.AddScoped<CrearDoctorUseCase>();
builder.Services.AddScoped<CrearEspecialidadUseCase>();


builder.Services.AddScoped<IHistoriaClinicaRepository, HistoriaClinicaRepository>();
builder.Services.AddScoped<CrearHistoriaClinicaUseCase>();

builder.Services.AddScoped<ConsultarHistoriaClinicaPorPacienteUseCase>();


builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<HospitalDbContext>()
    .AddDefaultTokenProviders();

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
