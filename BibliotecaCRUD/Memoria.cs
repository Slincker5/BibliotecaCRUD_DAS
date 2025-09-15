using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaCRUD
{
    public static class Memoria
    {
        public static List<Modelo.Libro> libros = new List<Modelo.Libro>();
        public static List<Modelo.Cliente> clientes = new List<Modelo.Cliente>();
        public static List<Modelo.Prestamo> prestamos = new List<Modelo.Prestamo>();
        static int secLibro = 0;
        static int secCliente = 0;
        static int secPrestamo = 0;

        public static int SiguienteLibroId()
        {
            secLibro += 1;
            return secLibro;
        }

        public static int SiguienteClienteId()
        {
            secCliente += 1;
            return secCliente;
        }

        public static int SiguientePrestamoId()
        {
            secPrestamo += 1;
            return secPrestamo;
        }

        public static void Inicializar()
        {
            if (libros.Count == 0)
            {
                libros.Add(new Modelo.Libro { id = SiguienteLibroId(), titulo = "Drácula", autor = "Bram Stoker", anio = 1897, disponible = true, vecesPrestado = 0 });
                libros.Add(new Modelo.Libro { id = SiguienteLibroId(), titulo = "El Resplandor", autor = "Stephen King", anio = 1977, disponible = true, vecesPrestado = 0 });
                libros.Add(new Modelo.Libro { id = SiguienteLibroId(), titulo = "La Caída de la Casa Usher", autor = "Edgar Allan Poe", anio = 1839, disponible = true, vecesPrestado = 0 });
                libros.Add(new Modelo.Libro { id = SiguienteLibroId(), titulo = "Cien años de soledad", autor = "Gabriel García Márquez", anio = 1967, disponible = true, vecesPrestado = 0 });
                libros.Add(new Modelo.Libro { id = SiguienteLibroId(), titulo = "1984", autor = "George Orwell", anio = 1949, disponible = true, vecesPrestado = 0 });
            }
            if (clientes.Count == 0)
            {
                clientes.Add(new Modelo.Cliente { id = SiguienteClienteId(), nombre = "Gerson Borja", correo = "gerson@udb.edu.sv" });
                clientes.Add(new Modelo.Cliente { id = SiguienteClienteId(), nombre = "Ana Pérez", correo = "ana@udb.edu.sv" });
                clientes.Add(new Modelo.Cliente { id = SiguienteClienteId(), nombre = "Luis Gómez", correo = "luis@udb.edu.sv" });
                clientes.Add(new Modelo.Cliente { id = SiguienteClienteId(), nombre = "María López", correo = "maria@udb.edu.sv" });
            }
        }

        public static Modelo.Prestamo PrestamoActivoPorLibro(int libroId)
        {
            return prestamos.LastOrDefault(p => p.libroId == libroId && p.fechaDevolucion == null);
        }

        public static int ConteoPrestamosPorCliente(int clienteId)
        {
            return prestamos.Count(p => p.clienteId == clienteId);
        }
    }
}
