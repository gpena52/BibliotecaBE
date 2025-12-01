using BibliotecaBE.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using System.Reflection.Emit;

namespace BibliotecaBE.Infraestructure.Persistence
{
    public class BibliotecaDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options)
          : base(options)
        {
        }

        public Microsoft.EntityFrameworkCore.DbSet<Usuario> Usuarios => Set<Usuario>();
        public Microsoft.EntityFrameworkCore.DbSet<Libro> Libros => Set<Libro>();
        public Microsoft.EntityFrameworkCore.DbSet<Reserva> Reservas => Set<Reserva>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.NombreCompleto)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(150);
            });

            modelBuilder.Entity<Libro>(entity =>
            {
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Autor).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Isbn).IsRequired().HasMaxLength(20);
            });

            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasOne(r => r.Usuario)
                      .WithMany(u => u.Reservas)
                      .HasForeignKey(r => r.UsuarioId);

                entity.HasOne(r => r.Libro)
                      .WithMany(l => l.Reservas)
                      .HasForeignKey(r => r.LibroId);
            });
        }
    }

}

