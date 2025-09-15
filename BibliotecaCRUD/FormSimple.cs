using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BibliotecaCRUD
{
    public partial class FormSimple : Form
    {
        BindingSource clientesFuente = new BindingSource();
        BindingSource prestamosFuente = new BindingSource();

        public FormSimple()
        {
            InitializeComponent();
            clientesGrid.AutoGenerateColumns = false;
            prestamosGrid.AutoGenerateColumns = false;
            CargarColumnasClientes();
            CargarColumnasPrestamos();
            CargarClientes();
            CargarClientesCombo();
            ActualizarPrestamosPorCliente();
        }

        void CargarColumnasClientes()
        {
            clientesGrid.Columns.Clear();
            var c0 = new DataGridViewTextBoxColumn();
            c0.DataPropertyName = "id";
            c0.HeaderText = "ID";
            c0.Width = 60;
            clientesGrid.Columns.Add(c0);
            var c1 = new DataGridViewTextBoxColumn();
            c1.DataPropertyName = "nombre";
            c1.HeaderText = "Nombre";
            c1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            clientesGrid.Columns.Add(c1);
            var c2 = new DataGridViewTextBoxColumn();
            c2.DataPropertyName = "correo";
            c2.HeaderText = "Correo Electrónico";
            c2.Width = 220;
            clientesGrid.Columns.Add(c2);
            clientesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            clientesGrid.MultiSelect = false;
            clientesGrid.ReadOnly = true;
        }

        class PrestamoVista
        {
            public int id { get; set; }
            public string libro { get; set; } = string.Empty;
            public DateTime fechaPrestamo { get; set; }
            public DateTime? fechaDevolucion { get; set; }
        }

        void CargarColumnasPrestamos()
        {
            prestamosGrid.Columns.Clear();
            var c0 = new DataGridViewTextBoxColumn();
            c0.DataPropertyName = "id";
            c0.HeaderText = "ID";
            c0.Width = 60;
            prestamosGrid.Columns.Add(c0);
            var c1 = new DataGridViewTextBoxColumn();
            c1.DataPropertyName = "libro";
            c1.HeaderText = "Libro";
            c1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            prestamosGrid.Columns.Add(c1);
            var c2 = new DataGridViewTextBoxColumn();
            c2.DataPropertyName = "fechaPrestamo";
            c2.HeaderText = "Fecha de Préstamo";
            c2.Width = 130;
            prestamosGrid.Columns.Add(c2);
            var c3 = new DataGridViewTextBoxColumn();
            c3.DataPropertyName = "fechaDevolucion";
            c3.HeaderText = "Fecha de Devolución";
            c3.Width = 140;
            prestamosGrid.Columns.Add(c3);
            prestamosGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            prestamosGrid.MultiSelect = false;
            prestamosGrid.ReadOnly = true;
        }

        void CargarClientes()
        {
            clientesFuente.DataSource = Memoria.clientes.ToList();
            clientesGrid.DataSource = clientesFuente;
        }

        void CargarClientesCombo()
        {
            usuarioCombo.DisplayMember = "nombre";
            usuarioCombo.ValueMember = "id";
            usuarioCombo.DataSource = Memoria.clientes.ToList();
        }

        void usuarioCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarPrestamosPorCliente();
        }

        void ActualizarPrestamosPorCliente()
        {
            if (usuarioCombo.SelectedValue == null) return;
            int cid = (int)usuarioCombo.SelectedValue;
            var lista = Memoria.prestamos
                .Where(p => p.clienteId == cid)
                .Select(p => new PrestamoVista
                {
                    id = p.id,
                    libro = Memoria.libros.FirstOrDefault(l => l.id == p.libroId)?.titulo ?? "",
                    fechaPrestamo = p.fechaPrestamo,
                    fechaDevolucion = p.fechaDevolucion
                })
                .ToList();
            prestamosFuente.DataSource = lista;
            prestamosGrid.DataSource = prestamosFuente;
        }

        Modelo.Cliente ClienteSeleccionado()
        {
            if (clientesGrid.CurrentRow == null) return null;
            return clientesGrid.CurrentRow.DataBoundItem as Modelo.Cliente;
        }

        PrestamoVista PrestamoSeleccionado()
        {
            if (prestamosGrid.CurrentRow == null) return null;
            return prestamosGrid.CurrentRow.DataBoundItem as PrestamoVista;
        }

        void agregarUsuarioButton_Click(object sender, EventArgs e)
        {
            var f = new FormCliente(null);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                CargarClientes();
                CargarClientesCombo();
                ActualizarPrestamosPorCliente();
            }
        }

        void editarUsuarioButton_Click(object sender, EventArgs e)
        {
            var c = ClienteSeleccionado();
            if (c == null)
            {
                MessageBox.Show("Seleccione un usuario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var f = new FormCliente(c);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                CargarClientes();
                CargarClientesCombo();
                ActualizarPrestamosPorCliente();
            }
        }

        void eliminarUsuarioButton_Click(object sender, EventArgs e)
        {
            var c = ClienteSeleccionado();
            if (c == null)
            {
                MessageBox.Show("Seleccione un usuario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var activo = Memoria.prestamos.Any(p => p.clienteId == c.id && p.fechaDevolucion == null);
            if (activo)
            {
                MessageBox.Show("No es posible eliminar un usuario con préstamo activo", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar el usuario seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Memoria.clientes.Remove(c);
                CargarClientes();
                CargarClientesCombo();
                ActualizarPrestamosPorCliente();
            }
        }

        void agregarPrestamoButton_Click(object sender, EventArgs e)
        {
            if (usuarioCombo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un usuario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int cid = (int)usuarioCombo.SelectedValue;
            var f = new FormNuevoPrestamo(cid);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                CargarClientes();
                CargarClientesCombo();
                ActualizarPrestamosPorCliente();
            }
        }

        void editarPrestamoButton_Click(object sender, EventArgs e)
        {
            var pv = PrestamoSeleccionado();
            if (pv == null)
            {
                MessageBox.Show("Seleccione un préstamo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var p = Memoria.prestamos.FirstOrDefault(x => x.id == pv.id);
            if (p == null) return;
            if (p.fechaDevolucion != null)
            {
                MessageBox.Show("El préstamo ya está devuelto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("¿Marcar devolución hoy?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                p.fechaDevolucion = DateTime.Now;
                var l = Memoria.libros.FirstOrDefault(x => x.id == p.libroId);
                if (l != null) l.disponible = true;
                ActualizarPrestamosPorCliente();
            }
        }

        void eliminarPrestamoButton_Click(object sender, EventArgs e)
        {
            var pv = PrestamoSeleccionado();
            if (pv == null)
            {
                MessageBox.Show("Seleccione un préstamo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var p = Memoria.prestamos.FirstOrDefault(x => x.id == pv.id);
            if (p == null) return;
            if (p.fechaDevolucion == null)
            {
                MessageBox.Show("No es posible eliminar un préstamo activo", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Eliminar el préstamo seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Memoria.prestamos.Remove(p);
                ActualizarPrestamosPorCliente();
            }
        }
    }
}
