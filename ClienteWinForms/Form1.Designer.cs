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
            this.txtEntrada = new System.Windows.Forms.TextBox();
            this.lblPalabra = new System.Windows.Forms.Label();
            this.txtPalabraClave = new System.Windows.Forms.TextBox();
            this.chkParalelo = new System.Windows.Forms.CheckBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // txtEntrada
            // 
            this.txtEntrada.Location = new System.Drawing.Point(12, 12);
            this.txtEntrada.Multiline = true;
            this.txtEntrada.Name = "txtEntrada";
            this.txtEntrada.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEntrada.Size = new System.Drawing.Size(796, 140);
            this.txtEntrada.TabIndex = 0;
            // 
            // lblPalabra
            // 
            this.lblPalabra.AutoSize = true;
            this.lblPalabra.Location = new System.Drawing.Point(12, 168);
            this.lblPalabra.Name = "lblPalabra";
            this.lblPalabra.Size = new System.Drawing.Size(96, 20);
            this.lblPalabra.TabIndex = 1;
            this.lblPalabra.Text = "Palabra clave:";
            // 
            // txtPalabraClave
            // 
            this.txtPalabraClave.Location = new System.Drawing.Point(115, 165);
            this.txtPalabraClave.Name = "txtPalabraClave";
            this.txtPalabraClave.Size = new System.Drawing.Size(135, 27);
            this.txtPalabraClave.TabIndex = 2;
            this.txtPalabraClave.Text = "sistemas";
            // 
            // chkParalelo
            // 
            this.chkParalelo.AutoSize = true;
            this.chkParalelo.Checked = true;
            this.chkParalelo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkParalelo.Location = new System.Drawing.Point(270, 167);
            this.chkParalelo.Name = "chkParalelo";
            this.chkParalelo.Size = new System.Drawing.Size(295, 24);
            this.chkParalelo.TabIndex = 3;
            this.chkParalelo.Text = "Modo Paralelo (Parallel.ForEach / Invoke)";
            this.chkParalelo.UseVisualStyleBackColor = true;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(12, 202);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(180, 35);
            this.btnEnviar.TabIndex = 4;
            this.btnEnviar.Text = "Analizar en Servidor";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(205, 210);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(115, 20);
            this.lblEstado.TabIndex = 5;
            this.lblEstado.Text = "Listo para enviar";
            // 
            // dgvResultados
            // 
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultados.Location = new System.Drawing.Point(12, 250);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.Size = new System.Drawing.Size(796, 218);
            this.dgvResultados.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.chkParalelo);
            this.Controls.Add(this.txtPalabraClave);
            this.Controls.Add(this.lblPalabra);
            this.Controls.Add(this.txtEntrada);
            this.Name = "Form1";
            this.Text = "Sistema Distribuido de Análisis Textual sobre .NET";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtEntrada;
        private System.Windows.Forms.Label lblPalabra;
        private System.Windows.Forms.TextBox txtPalabraClave;
        private System.Windows.Forms.CheckBox chkParalelo;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.DataGridView dgvResultados;
    }
}