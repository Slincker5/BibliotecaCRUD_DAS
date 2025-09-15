namespace BibliotecaCRUD.Modelo
{
    public class Libro
    {
        public int id { get; set; }
        public string titulo { get; set; } = string.Empty;
        public string autor { get; set; } = string.Empty;
        public int anio { get; set; }
        public bool disponible { get; set; }
        public int vecesPrestado { get; set; }
    }
}
