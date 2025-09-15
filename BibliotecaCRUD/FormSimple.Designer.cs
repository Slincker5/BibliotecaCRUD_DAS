using System.Windows.Forms;
using System.Drawing;

namespace BibliotecaCRUD
{
    partial class FormSimple
    {
        Label titulo;
        GroupBox grupoUsuarios;
        GroupBox grupoPrestamos;
        public DataGridView clientesGrid;
        public DataGridView prestamosGrid;
        public Button agregarUsuarioButton;
        public Button editarUsuarioButton;
        public Button eliminarUsuarioButton;
        public Button agregarPrestamoButton;
        public Button editarPrestamoButton;
        public Button eliminarPrestamoButton;
        public ComboBox usuarioCombo;

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel();
            titulo = new Label();
            grupoUsuarios = new GroupBox();
            panelUsuarios = new TableLayoutPanel();
            clientesGrid = new DataGridView();
            barraUsuarios = new FlowLayoutPanel();
            agregarUsuarioButton = new Button();
            editarUsuarioButton = new Button();
            eliminarUsuarioButton = new Button();
            grupoPrestamos = new GroupBox();
            panelPrestamos = new TableLayoutPanel();
            usuarioCombo = new ComboBox();
            prestamosGrid = new DataGridView();
            barraPrestamos = new FlowLayoutPanel();
            agregarPrestamoButton = new Button();
            editarPrestamoButton = new Button();
            eliminarPrestamoButton = new Button();
            layout.SuspendLayout();
            grupoUsuarios.SuspendLayout();
            panelUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)clientesGrid).BeginInit();
            barraUsuarios.SuspendLayout();
            grupoPrestamos.SuspendLayout();
            panelPrestamos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)prestamosGrid).BeginInit();
            barraPrestamos.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            layout.Controls.Add(titulo, 0, 0);
            layout.Controls.Add(grupoUsuarios, 0, 1);
            layout.Controls.Add(grupoPrestamos, 1, 1);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(12);
            layout.RowCount = 2;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Size = new Size(984, 661);
            layout.TabIndex = 0;
            // 
            // titulo
            // 
            layout.SetColumnSpan(titulo, 2);
            titulo.Dock = DockStyle.Fill;
            titulo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            titulo.Location = new Point(15, 12);
            titulo.Name = "titulo";
            titulo.Size = new Size(954, 60);
            titulo.TabIndex = 0;
            titulo.Text = "GESTIÓN DE BIBLIOTECA UDB";
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grupoUsuarios
            // 
            grupoUsuarios.Controls.Add(panelUsuarios);
            grupoUsuarios.Dock = DockStyle.Fill;
            grupoUsuarios.Location = new Point(15, 75);
            grupoUsuarios.Name = "grupoUsuarios";
            grupoUsuarios.Size = new Size(522, 571);
            grupoUsuarios.TabIndex = 1;
            grupoUsuarios.TabStop = false;
            grupoUsuarios.Text = "Administrar Usuarios";
            // 
            // panelUsuarios
            // 
            panelUsuarios.ColumnCount = 1;
            panelUsuarios.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            panelUsuarios.Controls.Add(clientesGrid, 0, 0);
            panelUsuarios.Controls.Add(barraUsuarios, 0, 1);
            panelUsuarios.Dock = DockStyle.Fill;
            panelUsuarios.Location = new Point(3, 19);
            panelUsuarios.Name = "panelUsuarios";
            panelUsuarios.RowCount = 2;
            panelUsuarios.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelUsuarios.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelUsuarios.Size = new Size(516, 549);
            panelUsuarios.TabIndex = 0;
            // 
            // clientesGrid
            // 
            clientesGrid.Dock = DockStyle.Fill;
            clientesGrid.Location = new Point(3, 3);
            clientesGrid.Name = "clientesGrid";
            clientesGrid.Size = new Size(510, 493);
            clientesGrid.TabIndex = 0;
            // 
            // barraUsuarios
            // 
            barraUsuarios.Controls.Add(agregarUsuarioButton);
            barraUsuarios.Controls.Add(editarUsuarioButton);
            barraUsuarios.Controls.Add(eliminarUsuarioButton);
            barraUsuarios.Dock = DockStyle.Fill;
            barraUsuarios.Location = new Point(3, 502);
            barraUsuarios.Name = "barraUsuarios";
            barraUsuarios.Padding = new Padding(6);
            barraUsuarios.Size = new Size(510, 44);
            barraUsuarios.TabIndex = 1;
            // 
            // agregarUsuarioButton
            // 
            agregarUsuarioButton.Location = new Point(9, 9);
            agregarUsuarioButton.Name = "agregarUsuarioButton";
            agregarUsuarioButton.Size = new Size(100, 23);
            agregarUsuarioButton.TabIndex = 0;
            agregarUsuarioButton.Text = "+ Añadir";
            agregarUsuarioButton.Click += agregarUsuarioButton_Click;
            // 
            // editarUsuarioButton
            // 
            editarUsuarioButton.Location = new Point(115, 9);
            editarUsuarioButton.Name = "editarUsuarioButton";
            editarUsuarioButton.Size = new Size(100, 23);
            editarUsuarioButton.TabIndex = 1;
            editarUsuarioButton.Text = "Editar";
            editarUsuarioButton.Click += editarUsuarioButton_Click;
            // 
            // eliminarUsuarioButton
            // 
            eliminarUsuarioButton.Location = new Point(221, 9);
            eliminarUsuarioButton.Name = "eliminarUsuarioButton";
            eliminarUsuarioButton.Size = new Size(100, 23);
            eliminarUsuarioButton.TabIndex = 2;
            eliminarUsuarioButton.Text = "Eliminar";
            eliminarUsuarioButton.Click += eliminarUsuarioButton_Click;
            // 
            // grupoPrestamos
            // 
            grupoPrestamos.Controls.Add(panelPrestamos);
            grupoPrestamos.Dock = DockStyle.Fill;
            grupoPrestamos.Location = new Point(543, 75);
            grupoPrestamos.Name = "grupoPrestamos";
            grupoPrestamos.Size = new Size(426, 571);
            grupoPrestamos.TabIndex = 2;
            grupoPrestamos.TabStop = false;
            grupoPrestamos.Text = "Gestionar Préstamos";
            // 
            // panelPrestamos
            // 
            panelPrestamos.ColumnCount = 1;
            panelPrestamos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            panelPrestamos.Controls.Add(usuarioCombo, 0, 0);
            panelPrestamos.Controls.Add(prestamosGrid, 0, 1);
            panelPrestamos.Controls.Add(barraPrestamos, 0, 2);
            panelPrestamos.Dock = DockStyle.Fill;
            panelPrestamos.Location = new Point(3, 19);
            panelPrestamos.Name = "panelPrestamos";
            panelPrestamos.RowCount = 3;
            panelPrestamos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panelPrestamos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelPrestamos.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelPrestamos.Size = new Size(420, 549);
            panelPrestamos.TabIndex = 0;
            // 
            // usuarioCombo
            // 
            usuarioCombo.Dock = DockStyle.Fill;
            usuarioCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            usuarioCombo.Location = new Point(3, 3);
            usuarioCombo.Name = "usuarioCombo";
            usuarioCombo.Size = new Size(414, 23);
            usuarioCombo.TabIndex = 0;
            usuarioCombo.SelectedIndexChanged += usuarioCombo_SelectedIndexChanged;
            // 
            // prestamosGrid
            // 
            prestamosGrid.Dock = DockStyle.Fill;
            prestamosGrid.Location = new Point(3, 43);
            prestamosGrid.Name = "prestamosGrid";
            prestamosGrid.Size = new Size(414, 453);
            prestamosGrid.TabIndex = 1;
            // 
            // barraPrestamos
            // 
            barraPrestamos.Controls.Add(agregarPrestamoButton);
            barraPrestamos.Controls.Add(editarPrestamoButton);
            barraPrestamos.Controls.Add(eliminarPrestamoButton);
            barraPrestamos.Dock = DockStyle.Fill;
            barraPrestamos.Location = new Point(3, 502);
            barraPrestamos.Name = "barraPrestamos";
            barraPrestamos.Padding = new Padding(6);
            barraPrestamos.Size = new Size(414, 44);
            barraPrestamos.TabIndex = 2;
            // 
            // agregarPrestamoButton
            // 
            agregarPrestamoButton.Location = new Point(9, 9);
            agregarPrestamoButton.Name = "agregarPrestamoButton";
            agregarPrestamoButton.Size = new Size(100, 23);
            agregarPrestamoButton.TabIndex = 0;
            agregarPrestamoButton.Text = "Prestar libro";
            agregarPrestamoButton.Click += agregarPrestamoButton_Click;
            // 
            // editarPrestamoButton
            // 
            editarPrestamoButton.Location = new Point(115, 9);
            editarPrestamoButton.Name = "editarPrestamoButton";
            editarPrestamoButton.Size = new Size(100, 23);
            editarPrestamoButton.TabIndex = 1;
            editarPrestamoButton.Text = "Devolver libro";
            editarPrestamoButton.Click += editarPrestamoButton_Click;
            // 
            // eliminarPrestamoButton
            // 
            eliminarPrestamoButton.Location = new Point(221, 9);
            eliminarPrestamoButton.Name = "eliminarPrestamoButton";
            eliminarPrestamoButton.Size = new Size(100, 23);
            eliminarPrestamoButton.TabIndex = 2;
            eliminarPrestamoButton.Text = "Eliminar";
            eliminarPrestamoButton.Click += eliminarPrestamoButton_Click;
            // 
            // FormSimple
            // 
            ClientSize = new Size(984, 661);
            Controls.Add(layout);
            Name = "FormSimple";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Biblioteca";
            layout.ResumeLayout(false);
            grupoUsuarios.ResumeLayout(false);
            panelUsuarios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)clientesGrid).EndInit();
            barraUsuarios.ResumeLayout(false);
            grupoPrestamos.ResumeLayout(false);
            panelPrestamos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)prestamosGrid).EndInit();
            barraPrestamos.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TableLayoutPanel layout;
        private TableLayoutPanel panelUsuarios;
        private FlowLayoutPanel barraUsuarios;
        private TableLayoutPanel panelPrestamos;
        private FlowLayoutPanel barraPrestamos;
    }
}
