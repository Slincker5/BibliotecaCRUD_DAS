using System.Windows.Forms;

namespace BibliotecaCRUD
{
    partial class FormCliente
    {
        public TextBox nombreText;
        public TextBox correoText;
        public Button guardarButton;
        public Button cancelarButton;

        private void InitializeComponent()
        {
            panel = new TableLayoutPanel();
            l1 = new Label();
            nombreText = new TextBox();
            l2 = new Label();
            correoText = new TextBox();
            botones = new FlowLayoutPanel();
            guardarButton = new Button();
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
            panel.Controls.Add(nombreText, 1, 0);
            panel.Controls.Add(l2, 0, 1);
            panel.Controls.Add(correoText, 1, 1);
            panel.Controls.Add(botones, 0, 2);
            panel.Dock = DockStyle.Fill;
            panel.Location = new System.Drawing.Point(0, 0);
            panel.Name = "panel";
            panel.RowCount = 3;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panel.Size = new System.Drawing.Size(404, 181);
            panel.TabIndex = 0;
            // 
            // l1
            // 
            l1.Location = new System.Drawing.Point(3, 0);
            l1.Name = "l1";
            l1.Size = new System.Drawing.Size(100, 23);
            l1.TabIndex = 0;
            l1.Text = "Nombre";
            l1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nombreText
            // 
            nombreText.Dock = DockStyle.Fill;
            nombreText.Location = new System.Drawing.Point(123, 3);
            nombreText.Name = "nombreText";
            nombreText.Size = new System.Drawing.Size(278, 23);
            nombreText.TabIndex = 1;
            // 
            // l2
            // 
            l2.Location = new System.Drawing.Point(3, 40);
            l2.Name = "l2";
            l2.Size = new System.Drawing.Size(100, 23);
            l2.TabIndex = 2;
            l2.Text = "Correo";
            l2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // correoText
            // 
            correoText.Dock = DockStyle.Fill;
            correoText.Location = new System.Drawing.Point(123, 43);
            correoText.Name = "correoText";
            correoText.Size = new System.Drawing.Size(278, 23);
            correoText.TabIndex = 3;
            // 
            // botones
            // 
            panel.SetColumnSpan(botones, 2);
            botones.Controls.Add(guardarButton);
            botones.Controls.Add(cancelarButton);
            botones.Dock = DockStyle.Fill;
            botones.FlowDirection = FlowDirection.RightToLeft;
            botones.Location = new System.Drawing.Point(3, 83);
            botones.Name = "botones";
            botones.Size = new System.Drawing.Size(398, 95);
            botones.TabIndex = 4;
            // 
            // guardarButton
            // 
            guardarButton.Location = new System.Drawing.Point(320, 3);
            guardarButton.Name = "guardarButton";
            guardarButton.Size = new System.Drawing.Size(75, 23);
            guardarButton.TabIndex = 0;
            guardarButton.Text = "Guardar";
            guardarButton.Click += guardarButton_Click;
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
            // FormCliente
            // 
            ClientSize = new System.Drawing.Size(404, 181);
            Controls.Add(panel);
            Name = "FormCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cliente";
            panel.ResumeLayout(false);
            panel.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TableLayoutPanel panel;
        private Label l1;
        private Label l2;
        private FlowLayoutPanel botones;
    }
}
