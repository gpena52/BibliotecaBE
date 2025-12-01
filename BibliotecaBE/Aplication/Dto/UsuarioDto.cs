namespace BibliotecaBE.Aplication.Dto
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string Email { get; set; } = null!;
    }

    public class CrearUsuarioDto
    {
        public string NombreCompleto { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
