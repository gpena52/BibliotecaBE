using static BibliotecaBE.Aplication.Dto.ReservDto;

namespace BibliotecaBE.Aplication.Interfaces
{
    public interface IReservaService
    {
        Task<ReservaDto?> CreateReservaAsync(CrearReservaDto dto);
        Task<IEnumerable<ReservaDto>> GetReservasUsuarioAsync(int usuarioId);
    }
}
