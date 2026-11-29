namespace ClienteWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblEstadoServidor = new System.Windows.Forms.Label();
            this.btnConfigUrl = new System.Windows.Forms.Button();
            this.pnlCardEntrada = new System.Windows.Forms.Panel();
            this.lblSecEntrada = new System.Windows.Forms.Label();
            this.txtEntrada = new System.Windows.Forms.TextBox();
            this.btnCargarArchivo = new System.Windows.Forms.Button();
            this.btnLoteMasivo = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblPalabra = new System.Windows.Forms.Label();
            this.txtPalabraClave = new System.Windows.Forms.TextBox();
            this.chkParalelo = new System.Windows.Forms.CheckBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.btnBenchmark = new System.Windows.Forms.Button();
            this.pnlCardMetricas = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblBenchmarkInfo = new System.Windows.Forms.Label();
            this.pnlFondoBarraSeq = new System.Windows.Forms.Panel();
            this.pnlBarraSeq = new System.Windows.Forms.Panel();
            this.pnlFondoBarraPar = new System.Windows.Forms.Panel();
            this.pnlBarraPar = new System.Windows.Forms.Panel();
            this.pnlCardResultados = new System.Windows.Forms.Panel();
            this.lblSecResultados = new System.Windows.Forms.Label();
            this.btnExportarCsv = new System.Windows.Forms.Button();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlCardEntrada.SuspendLayout();
            this.pnlCardMetricas.SuspendLayout();
            this.pnlFondoBarraSeq.SuspendLayout();
            this.pnlFondoBarraPar.SuspendLayout();
            this.pnlCardResultados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlHeader.Controls.Add(this.btnConfigUrl);
            this.pnlHeader.Controls.Add(this.lblEstadoServidor);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1020, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(18, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(486, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Sistema Distribuido de Análisis Textual sobre .NET";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 40);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(431, 20);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Arquitectura Cliente-Servidor • Servicio REST • Paralelismo Multinúcleo TPL";
            // 
            // lblEstadoServidor
            // 
            this.lblEstadoServidor.AutoSize = true;
            this.lblEstadoServidor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadoServidor.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            this.lblEstadoServidor.Location = new System.Drawing.Point(640, 24);
            this.lblEstadoServidor.Name = "lblEstadoServidor";
            this.lblEstadoServidor.Size = new System.Drawing.Size(195, 20);
            this.lblEstadoServidor.TabIndex = 2;
            this.lblEstadoServidor.Text = "● Comprobando servidor...";
            // 
            // btnConfigUrl
            // 
            this.btnConfigUrl.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnConfigUrl.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnConfigUrl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigUrl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConfigUrl.ForeColor = System.Drawing.Color.White;
            this.btnConfigUrl.Location = new System.Drawing.Point(895, 17);
            this.btnConfigUrl.Name = "btnConfigUrl";
            this.btnConfigUrl.Size = new System.Drawing.Size(108, 34);
            this.btnConfigUrl.TabIndex = 3;
            this.btnConfigUrl.Text = "⚙ Servidor";
            this.btnConfigUrl.UseVisualStyleBackColor = false;
            this.btnConfigUrl.Click += new System.EventHandler(this.btnConfigUrl_Click);
            // 
            // pnlCardEntrada
            // 
            this.pnlCardEntrada.BackColor = System.Drawing.Color.White;
            this.pnlCardEntrada.Controls.Add(this.btnBenchmark);
            this.pnlCardEntrada.Controls.Add(this.btnEnviar);
            this.pnlCardEntrada.Controls.Add(this.chkParalelo);
            this.pnlCardEntrada.Controls.Add(this.txtPalabraClave);
            this.pnlCardEntrada.Controls.Add(this.lblPalabra);
            this.pnlCardEntrada.Controls.Add(this.btnLimpiar);
            this.pnlCardEntrada.Controls.Add(this.btnLoteMasivo);
            this.pnlCardEntrada.Controls.Add(this.btnCargarArchivo);
            this.pnlCardEntrada.Controls.Add(this.txtEntrada);
            this.pnlCardEntrada.Controls.Add(this.lblSecEntrada);
            this.pnlCardEntrada.Location = new System.Drawing.Point(16, 82);
            this.pnlCardEntrada.Name = "pnlCardEntrada";
            this.pnlCardEntrada.Size = new System.Drawing.Size(988, 226);
            this.pnlCardEntrada.TabIndex = 1;
            // 
            // lblSecEntrada
            // 
            this.lblSecEntrada.AutoSize = true;
            this.lblSecEntrada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSecEntrada.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSecEntrada.Location = new System.Drawing.Point(14, 10);
            this.lblSecEntrada.Name = "lblSecEntrada";
            this.lblSecEntrada.Size = new System.Drawing.Size(415, 20);
            this.lblSecEntrada.TabIndex = 0;
            this.lblSecEntrada.Text = "1. ENTRADA DE DOCUMENTOS (Cada línea es un documento del lote)";
            // 
            // txtEntrada
            // 
            this.txtEntrada.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtEntrada.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEntrada.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtEntrada.Location = new System.Drawing.Point(14, 34);
            this.txtEntrada.Multiline = true;
            this.txtEntrada.Name = "txtEntrada";
            this.txtEntrada.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEntrada.Size = new System.Drawing.Size(960, 130);
            this.txtEntrada.TabIndex = 1;
            // 
            // btnCargarArchivo
            // 
            this.btnCargarArchivo.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCargarArchivo.FlatAppearance.BorderSize = 0;
            this.btnCargarArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarArchivo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCargarArchivo.ForeColor = System.Drawing.Color.White;
            this.btnCargarArchivo.Location = new System.Drawing.Point(14, 176);
            this.btnCargarArchivo.Name = "btnCargarArchivo";
            this.btnCargarArchivo.Size = new System.Drawing.Size(122, 35);
            this.btnCargarArchivo.TabIndex = 2;
            this.btnCargarArchivo.Text = "📂 Cargar .txt";
            this.btnCargarArchivo.UseVisualStyleBackColor = false;
            this.btnCargarArchivo.Click += new System.EventHandler(this.btnCargarArchivo_Click);
            // 
            // btnLoteMasivo
            // 
            this.btnLoteMasivo.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnLoteMasivo.FlatAppearance.BorderSize = 0;
            this.btnLoteMasivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoteMasivo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLoteMasivo.ForeColor = System.Drawing.Color.White;
            this.btnLoteMasivo.Location = new System.Drawing.Point(144, 176);
            this.btnLoteMasivo.Name = "btnLoteMasivo";
            this.btnLoteMasivo.Size = new System.Drawing.Size(172, 35);
            this.btnLoteMasivo.TabIndex = 3;
            this.btnLoteMasivo.Text = "⚡ Lote (2.000 docs)";
            this.btnLoteMasivo.UseVisualStyleBackColor = false;
            this.btnLoteMasivo.Click += new System.EventHandler(this.btnLoteMasivo_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLimpiar.Location = new System.Drawing.Point(324, 176);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(85, 35);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblPalabra
            // 
            this.lblPalabra.AutoSize = true;
            this.lblPalabra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPalabra.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPalabra.Location = new System.Drawing.Point(418, 184);
            this.lblPalabra.Name = "lblPalabra";
            this.lblPalabra.Size = new System.Drawing.Size(89, 20);
            this.lblPalabra.TabIndex = 5;
            this.lblPalabra.Text = "Palabra clave:";
            // 
            // txtPalabraClave
            // 
            this.txtPalabraClave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPalabraClave.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPalabraClave.Location = new System.Drawing.Point(510, 180);
            this.txtPalabraClave.Name = "txtPalabraClave";
            this.txtPalabraClave.Size = new System.Drawing.Size(95, 29);
            this.txtPalabraClave.TabIndex = 6;
            this.txtPalabraClave.Text = "sistemas";
            // 
            // chkParalelo
            // 
            this.chkParalelo.AutoSize = true;
            this.chkParalelo.Checked = true;
            this.chkParalelo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkParalelo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkParalelo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.chkParalelo.Location = new System.Drawing.Point(613, 182);
            this.chkParalelo.Name = "chkParalelo";
            this.chkParalelo.Size = new System.Drawing.Size(118, 24);
            this.chkParalelo.TabIndex = 7;
            this.chkParalelo.Text = "Paralelo (TPL)";
            this.chkParalelo.UseVisualStyleBackColor = true;
            // 
            // btnEnviar
            // 
            this.btnEnviar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnEnviar.FlatAppearance.BorderSize = 0;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnviar.ForeColor = System.Drawing.Color.White;
            this.btnEnviar.Location = new System.Drawing.Point(736, 176);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(112, 35);
            this.btnEnviar.TabIndex = 8;
            this.btnEnviar.Text = "▶ Analizar";
            this.btnEnviar.UseVisualStyleBackColor = false;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // btnBenchmark
            // 
            this.btnBenchmark.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnBenchmark.FlatAppearance.BorderSize = 0;
            this.btnBenchmark.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBenchmark.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBenchmark.ForeColor = System.Drawing.Color.White;
            this.btnBenchmark.Location = new System.Drawing.Point(854, 176);
            this.btnBenchmark.Name = "btnBenchmark";
            this.btnBenchmark.Size = new System.Drawing.Size(120, 35);
            this.btnBenchmark.TabIndex = 9;
            this.btnBenchmark.Text = "📊 Benchmark";
            this.btnBenchmark.UseVisualStyleBackColor = false;
            this.btnBenchmark.Click += new System.EventHandler(this.btnBenchmark_Click);
            // 
            // pnlCardMetricas
            // 
            this.pnlCardMetricas.BackColor = System.Drawing.Color.White;
            this.pnlCardMetricas.Controls.Add(this.pnlFondoBarraPar);
            this.pnlCardMetricas.Controls.Add(this.pnlFondoBarraSeq);
            this.pnlCardMetricas.Controls.Add(this.lblBenchmarkInfo);
            this.pnlCardMetricas.Controls.Add(this.progressBar);
            this.pnlCardMetricas.Controls.Add(this.lblEstado);
            this.pnlCardMetricas.Location = new System.Drawing.Point(16, 320);
            this.pnlCardMetricas.Name = "pnlCardMetricas";
            this.pnlCardMetricas.Size = new System.Drawing.Size(988, 94);
            this.pnlCardMetricas.TabIndex = 2;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblEstado.Location = new System.Drawing.Point(14, 10);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(270, 21);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Listo para enviar peticiones al servidor.";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(754, 11);
            this.progressBar.MarqueeAnimationSpeed = 25;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(220, 18);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.TabIndex = 1;
            this.progressBar.Visible = false;
            // 
            // lblBenchmarkInfo
            // 
            this.lblBenchmarkInfo.AutoSize = true;
            this.lblBenchmarkInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBenchmarkInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBenchmarkInfo.Location = new System.Drawing.Point(14, 38);
            this.lblBenchmarkInfo.Name = "lblBenchmarkInfo";
            this.lblBenchmarkInfo.Size = new System.Drawing.Size(555, 20);
            this.lblBenchmarkInfo.TabIndex = 2;
            this.lblBenchmarkInfo.Text = "Comparativa de rendimiento: Pulsa '📊 Benchmark' para medir Secuencial vs. Paralelo.";
            // 
            // pnlFondoBarraSeq
            // 
            this.pnlFondoBarraSeq.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlFondoBarraSeq.Controls.Add(this.pnlBarraSeq);
            this.pnlFondoBarraSeq.Location = new System.Drawing.Point(14, 64);
            this.pnlFondoBarraSeq.Name = "pnlFondoBarraSeq";
            this.pnlFondoBarraSeq.Size = new System.Drawing.Size(470, 16);
            this.pnlFondoBarraSeq.TabIndex = 3;
            // 
            // pnlBarraSeq
            // 
            this.pnlBarraSeq.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.pnlBarraSeq.Location = new System.Drawing.Point(0, 0);
            this.pnlBarraSeq.Name = "pnlBarraSeq";
            this.pnlBarraSeq.Size = new System.Drawing.Size(0, 16);
            this.pnlBarraSeq.TabIndex = 0;
            // 
            // pnlFondoBarraPar
            // 
            this.pnlFondoBarraPar.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlFondoBarraPar.Controls.Add(this.pnlBarraPar);
            this.pnlFondoBarraPar.Location = new System.Drawing.Point(504, 64);
            this.pnlFondoBarraPar.Name = "pnlFondoBarraPar";
            this.pnlFondoBarraPar.Size = new System.Drawing.Size(470, 16);
            this.pnlFondoBarraPar.TabIndex = 4;
            // 
            // pnlBarraPar
            // 
            this.pnlBarraPar.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.pnlBarraPar.Location = new System.Drawing.Point(0, 0);
            this.pnlBarraPar.Name = "pnlBarraPar";
            this.pnlBarraPar.Size = new System.Drawing.Size(0, 16);
            this.pnlBarraPar.TabIndex = 0;
            // 
            // pnlCardResultados
            // 
            this.pnlCardResultados.BackColor = System.Drawing.Color.White;
            this.pnlCardResultados.Controls.Add(this.dgvResultados);
            this.pnlCardResultados.Controls.Add(this.btnExportarCsv);
            this.pnlCardResultados.Controls.Add(this.lblSecResultados);
            this.pnlCardResultados.Location = new System.Drawing.Point(16, 426);
            this.pnlCardResultados.Name = "pnlCardResultados";
            this.pnlCardResultados.Size = new System.Drawing.Size(988, 246);
            this.pnlCardResultados.TabIndex = 3;
            // 
            // lblSecResultados
            // 
            this.lblSecResultados.AutoSize = true;
            this.lblSecResultados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSecResultados.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSecResultados.Location = new System.Drawing.Point(14, 12);
            this.lblSecResultados.Name = "lblSecResultados";
            this.lblSecResultados.Size = new System.Drawing.Size(344, 20);
            this.lblSecResultados.TabIndex = 0;
            this.lblSecResultados.Text = "2. RESULTADOS DEL PROCESAMIENTO DISTRIBUIDO";
            // 
            // btnExportarCsv
            // 
            this.btnExportarCsv.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnExportarCsv.FlatAppearance.BorderSize = 0;
            this.btnExportarCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarCsv.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarCsv.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnExportarCsv.Location = new System.Drawing.Point(842, 7);
            this.btnExportarCsv.Name = "btnExportarCsv";
            this.btnExportarCsv.Size = new System.Drawing.Size(132, 30);
            this.btnExportarCsv.TabIndex = 1;
            this.btnExportarCsv.Text = "💾 Exportar CSV";
            this.btnExportarCsv.UseVisualStyleBackColor = false;
            this.btnExportarCsv.Click += new System.EventHandler(this.btnExportarCsv_Click);
            // 
            // dgvResultados
            // 
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.AllowUserToDeleteRows = false;
            this.dgvResultados.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultados.Location = new System.Drawing.Point(14, 44);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.ReadOnly = true;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Size = new System.Drawing.Size(960, 190);
            this.dgvResultados.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1020, 686);
            this.Controls.Add(this.pnlCardResultados);
            this.Controls.Add(this.pnlCardMetricas);
            this.Controls.Add(this.pnlCardEntrada);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Distribuido de Análisis Textual sobre .NET";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCardEntrada.ResumeLayout(false);
            this.pnlCardEntrada.PerformLayout();
            this.pnlCardMetricas.ResumeLayout(false);
            this.pnlCardMetricas.PerformLayout();
            this.pnlFondoBarraSeq.ResumeLayout(false);
            this.pnlFondoBarraPar.ResumeLayout(false);
            this.pnlCardResultados.ResumeLayout(false);
            this.pnlCardResultados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblEstadoServidor;
        private System.Windows.Forms.Button btnConfigUrl;
        private System.Windows.Forms.Panel pnlCardEntrada;
        private System.Windows.Forms.Label lblSecEntrada;
        private System.Windows.Forms.TextBox txtEntrada;
        private System.Windows.Forms.Button btnCargarArchivo;
        private System.Windows.Forms.Button btnLoteMasivo;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblPalabra;
        private System.Windows.Forms.TextBox txtPalabraClave;
        private System.Windows.Forms.CheckBox chkParalelo;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Button btnBenchmark;
        private System.Windows.Forms.Panel pnlCardMetricas;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblBenchmarkInfo;
        private System.Windows.Forms.Panel pnlFondoBarraSeq;
        private System.Windows.Forms.Panel pnlBarraSeq;
        private System.Windows.Forms.Panel pnlFondoBarraPar;
        private System.Windows.Forms.Panel pnlBarraPar;
        private System.Windows.Forms.Panel pnlCardResultados;
        private System.Windows.Forms.Label lblSecResultados;
        private System.Windows.Forms.Button btnExportarCsv;
        private System.Windows.Forms.DataGridView dgvResultados;
    }
}