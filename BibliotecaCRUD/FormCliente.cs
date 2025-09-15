using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BibliotecaCRUD
{
    public partial class FormCliente : Form
    {
        Modelo.Cliente cliente;
        bool esEdicion;

        public FormCliente(Modelo.Cliente c)
        {
            InitializeComponent();
            esEdicion = c != null;
            cliente = c;
            if (esEdicion)
            {
                nombreText.Text = c.nombre;
                correoText.Text = c.correo;
            }
        }

        bool CorreoValido(string correo)
        {
            var r = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return r.IsMatch(correo);
        }

        void guardarButton_Click(object sender, EventArgs e)
        {
            var nombre = nombreText.Text.Trim();
            var correo = correoText.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CorreoValido(correo))
            {
                MessageBox.Show("El correo no tiene un formato válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var existe = Memoria.clientes.Any(x => x.correo.ToLower() == correo && (!esEdicion || x.id != cliente.id));
            if (existe)
            {
                MessageBox.Show("El correo ya está registrado", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!esEdicion)
            {
                var nuevo = new Modelo.Cliente { id = Memoria.SiguienteClienteId(), nombre = nombre, correo = correo };
                Memoria.clientes.Add(nuevo);
            }
            else
            {
                cliente.nombre = nombre;
                cliente.correo = correo;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        void cancelarButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
