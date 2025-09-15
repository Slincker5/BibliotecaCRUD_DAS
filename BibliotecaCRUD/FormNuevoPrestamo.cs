using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaCRUD
{
    public partial class FormNuevoPrestamo : Form
    {
        int clienteId;

        public FormNuevoPrestamo(int cid)
        {
            InitializeComponent();
            clienteId = cid;
            libroCombo.DisplayMember = "titulo";
            libroCombo.ValueMember = "id";
            libroCombo.DataSource = Memoria.libros.Where(l => l.disponible).ToList();
        }

        void confirmarButton_Click(object sender, EventArgs e)
        {
            if (libroCombo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un libro", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int libroId = (int)libroCombo.SelectedValue;
            var l = Memoria.libros.FirstOrDefault(x => x.id == libroId);
            if (l == null || !l.disponible)
            {
                MessageBox.Show("El libro no está disponible", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var p = new Modelo.Prestamo { id = Memoria.SiguientePrestamoId(), libroId = libroId, clienteId = clienteId, fechaPrestamo = DateTime.Now, fechaDevolucion = null };
            Memoria.prestamos.Add(p);
            l.disponible = false;
            l.vecesPrestado += 1;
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
