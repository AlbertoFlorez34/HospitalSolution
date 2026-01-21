using Hospital.Domain.Entities;
using Hospital.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Infrastructure.Persistence
{
    public class HospitalDbContext : IdentityDbContext<ApplicationUser>
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Doctor> Doctores { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }

        public DbSet<HistoriaClinica> HistoriasClinicas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Paciente>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Paciente>()
                .HasIndex(p => p.Documento)
                .IsUnique();

            modelBuilder.Entity<Cita>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<Doctor>()
                .HasKey(d => d.Id);

            modelBuilder.Entity<Especialidad>()
                .HasKey(e => e.Id);

            modelBuilder.Entity<HistoriaClinica>(entity =>
            {
                entity.HasKey(h => h.Id);

                entity.Property(h => h.Diagnostico)
                      .IsRequired()
                      .HasMaxLength(500);

                entity.Property(h => h.Observaciones)
                      .HasMaxLength(1000);
            });


        }
    }
}
