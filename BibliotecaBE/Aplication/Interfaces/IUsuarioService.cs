using BibliotecaBE.Aplication.Dto;

namespace BibliotecaBE.Aplication.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDto>> GetAllAsync();
        Task<UsuarioDto?> GetByIdAsync(int id);
        Task<UsuarioDto> CreateAsync(CrearUsuarioDto dto);
    }
}
