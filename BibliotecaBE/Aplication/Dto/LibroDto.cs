namespace BibliotecaBE.Aplication.Dto
{
    public class LibroDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Autor { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public int EjemplaresTotales { get; set; }
        public int EjemplaresDisponibles { get; set; }
    }

    public class CrearLibroDto
    {
        public string Titulo { get; set; } = null!;
        public string Autor { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public int EjemplaresTotales { get; set; }
    }
}
