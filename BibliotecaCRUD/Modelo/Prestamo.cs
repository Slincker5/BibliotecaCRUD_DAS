using System;

namespace BibliotecaCRUD.Modelo
{
    public class Prestamo
    {
        public int id { get; set; }
        public int libroId { get; set; }
        public int clienteId { get; set; }
        public DateTime fechaPrestamo { get; set; }
        public DateTime? fechaDevolucion { get; set; }
    }
}
