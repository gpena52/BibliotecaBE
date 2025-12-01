using BibliotecaBE.Aplication.Dto;
using BibliotecaBE.Aplication.Interfaces;
using BibliotecaBE.Domain.Entities;
using BibliotecaBE.Domain.Enums;
using BibliotecaBE.Infraestructure.Repositories;
using static BibliotecaBE.Aplication.Dto.ReservDto;


namespace BibliotecaBE.Aplication.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IGenericRepository<Reserva> _reservaRepo;
        private readonly IGenericRepository<Libro> _libroRepo;
        private readonly IGenericRepository<Usuario> _usuarioRepo;

        public ReservaService(
            IGenericRepository<Reserva> reservaRepo,
            IGenericRepository<Libro> libroRepo,
            IGenericRepository<Usuario> usuarioRepo)
        {
            _reservaRepo = reservaRepo;
            _libroRepo = libroRepo;
            _usuarioRepo = usuarioRepo;
        }

        public async Task<ReservDto.ReservaDto?> CreateReservaAsync(CrearReservaDto dto)
        {
            var usuario = await _usuarioRepo.GetByIdAsync(dto.UsuarioId);
            var libro = await _libroRepo.GetByIdAsync(dto.LibroId);

            if (usuario == null || libro == null) return null;
            if (libro.EjemplaresDisponibles <= 0) return null;

            var reserva = new Reserva
            {
                UsuarioId = dto.UsuarioId,
                LibroId = dto.LibroId,
                Estado = EstadoReserva.Activa,
                FechaReserva = DateTime.UtcNow
            };

            await _reservaRepo.AddAsync(reserva);

            libro.EjemplaresDisponibles -= 1;
            _libroRepo.Update(libro);

            await _reservaRepo.SaveChangesAsync();

            return new ReservaDto
            {
                Id = reserva.Id,
                UsuarioId = reserva.UsuarioId,
                LibroId = reserva.LibroId,
                Estado = reserva.Estado,
                FechaReserva = reserva.FechaReserva,
                FechaDevolucion = reserva.FechaDevolucion
            };
        }

        public async Task<IEnumerable<ReservaDto>> GetReservasUsuarioAsync(int usuarioId)
        {
            var reservas = await _reservaRepo.FindAsync(r => r.UsuarioId == usuarioId);

            return reservas.Select(r => new ReservaDto
            {
                Id = r.Id,
                UsuarioId = r.UsuarioId,
                LibroId = r.LibroId,
                Estado = r.Estado,
                FechaReserva = r.FechaReserva,
                FechaDevolucion = r.FechaDevolucion
            });
        }

       
    }
}
