using BibliotecaBE.Domain.Enums;

namespace BibliotecaBE.Aplication.Dto
{
    public class ReservDto
    {
        public class CrearReservaDto
        {
            public int UsuarioId { get; set; }
            public int LibroId { get; set; }
        }

        public class ReservaDto
        {
            public int Id { get; set; }
            public int UsuarioId { get; set; }
            public int LibroId { get; set; }
            public DateTime FechaReserva { get; set; }
            public DateTime? FechaDevolucion { get; set; }
            public EstadoReserva Estado { get; set; }
        }
    }
}
