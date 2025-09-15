using System;
using System.Windows.Forms;

namespace BibliotecaCRUD
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Memoria.Inicializar();
            Application.Run(new FormSimple());
        }
    }
}
