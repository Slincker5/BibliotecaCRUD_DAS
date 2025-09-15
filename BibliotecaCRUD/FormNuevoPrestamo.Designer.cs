using System.Windows.Forms;

namespace BibliotecaCRUD
{
    partial class FormNuevoPrestamo
    {
        public ComboBox libroCombo;
        public Button confirmarButton;
        public Button cancelarButton;

        private void InitializeComponent()
        {
            panel = new TableLayoutPanel();
            l1 = new Label();
            libroCombo = new ComboBox();
            botones = new FlowLayoutPanel();
            confirmarButton = new Button();
            cancelarButton = new Button();
            panel.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            // 
            // panel
            // 
            panel.ColumnCount = 2;
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.Controls.Add(l1, 0, 0);
            panel.Controls.Add(libroCombo, 1, 0);
            panel.Controls.Add(botones, 0, 1);
            panel.Dock = DockStyle.Fill;
            panel.Location = new System.Drawing.Point(0, 0);
            panel.Name = "panel";
            panel.RowCount = 2;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panel.Size = new System.Drawing.Size(404, 141);
            panel.TabIndex = 0;
            // 
            // l1
            // 
            l1.Location = new System.Drawing.Point(3, 0);
            l1.Name = "l1";
            l1.Size = new System.Drawing.Size(100, 23);
            l1.TabIndex = 0;
            l1.Text = "Libro";
            l1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // libroCombo
            // 
            libroCombo.Dock = DockStyle.Fill;
            libroCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            libroCombo.Location = new System.Drawing.Point(123, 3);
            libroCombo.Name = "libroCombo";
            libroCombo.Size = new System.Drawing.Size(278, 23);
            libroCombo.TabIndex = 1;
            // 
            // botones
            // 
            panel.SetColumnSpan(botones, 2);
            botones.Controls.Add(confirmarButton);
            botones.Controls.Add(cancelarButton);
            botones.Dock = DockStyle.Fill;
            botones.FlowDirection = FlowDirection.RightToLeft;
            botones.Location = new System.Drawing.Point(3, 43);
            botones.Name = "botones";
            botones.Size = new System.Drawing.Size(398, 95);
            botones.TabIndex = 2;
            // 
            // confirmarButton
            // 
            confirmarButton.Location = new System.Drawing.Point(320, 3);
            confirmarButton.Name = "confirmarButton";
            confirmarButton.Size = new System.Drawing.Size(75, 23);
            confirmarButton.TabIndex = 0;
            confirmarButton.Text = "Confirmar";
            confirmarButton.Click += confirmarButton_Click;
            // 
            // cancelarButton
            // 
            cancelarButton.Location = new System.Drawing.Point(239, 3);
            cancelarButton.Name = "cancelarButton";
            cancelarButton.Size = new System.Drawing.Size(75, 23);
            cancelarButton.TabIndex = 1;
            cancelarButton.Text = "Cancelar";
            cancelarButton.Click += cancelarButton_Click;
            // 
            // FormNuevoPrestamo
            // 
            ClientSize = new System.Drawing.Size(404, 141);
            Controls.Add(panel);
            Name = "FormNuevoPrestamo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nuevo Préstamo";
            panel.ResumeLayout(false);
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TableLayoutPanel panel;
        private Label l1;
        private FlowLayoutPanel botones;
    }
}
