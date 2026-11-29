namespace ClienteWinForms
{
    public class FormConfigServidor : Form
    {
        private TextBox txtUrl;
        private Button btnGuardar;
        private Button btnCancelar;

        public string UrlServidor { get; private set; }

        public FormConfigServidor(string urlActual)
        {
            UrlServidor = urlActual;
            Text = "Configuración del Nodo Servidor";
            Size = new Size(460, 185);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            var lblInfo = new Label
            {
                Text = "Dirección base del Servicio Web REST (Local o Cloud):",
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtUrl = new TextBox
            {
                Text = urlActual,
                Location = new Point(20, 48),
                Size = new Size(400, 27)
            };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(240, 95),
                Size = new Size(85, 32),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (s, e) => { UrlServidor = txtUrl.Text.Trim().TrimEnd('/'); };

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(335, 95),
                Size = new Size(85, 32),
                BackColor = Color.FromArgb(226, 232, 240),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancelar.FlatAppearance.BorderSize = 0;

            Controls.AddRange(new Control[] { lblInfo, txtUrl, btnGuardar, btnCancelar });
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }
    }
}