using BibliotecaBE.Domain.Enums;

namespace BibliotecaBE.Domain.Entities
{
    public class Reserva
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public int LibroId { get; set; }
        public Libro Libro { get; set; } = null!;

        public DateTime FechaReserva { get; set; } = DateTime.UtcNow;
        public DateTime? FechaDevolucion { get; set; }
        public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;
    }
}
