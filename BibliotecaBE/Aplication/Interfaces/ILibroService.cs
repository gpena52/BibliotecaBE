using BibliotecaBE.Aplication.Dto;

namespace BibliotecaBE.Aplication.Interfaces
{
    public interface ILibroService
    {
        Task<IEnumerable<LibroDto>> GetAllAsync();
        Task<LibroDto?> GetByIdAsync(int id);
        Task<LibroDto> CreateAsync(CrearLibroDto dto);
    }
}
