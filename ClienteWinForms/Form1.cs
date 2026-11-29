using System.Net.Http.Json;
using NucleoCompartido;

namespace ClienteWinForms
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEntrada.Text))
            {
                MessageBox.Show("Escribe al menos una línea de texto para analizar.");
                return;
            }

            btnEnviar.Enabled = false;
            lblEstado.Text = "Procesando en el servidor distribuido...";

            try
            {
                var lineas = txtEntrada.Text
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

                var solicitud = new SolicitudLote
                {
                    Textos = lineas,
                    UsarParalelismo = chkParalelo.Checked,
                    PalabraBuscar = txtPalabraClave.Text
                };

                string urlServidor = "https://localhost:7004/api/analisis/procesar";

                HttpResponseMessage respuesta = await httpClient.PostAsJsonAsync(urlServidor, solicitud);
                respuesta.EnsureSuccessStatusCode();

                var informe = await respuesta.Content.ReadFromJsonAsync<RespuestaAnalisis>();

                if (informe != null)
                {
                    dgvResultados.DataSource = informe.Resultados;
                    dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    lblEstado.Text = $"Modo {informe.ModoEjecucion} ({informe.NucleosDisponibles} núcleos CPU): " +
                                     $"{informe.Resultados.Count} docs en {informe.TiempoProcesamientoMs} ms.";
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error de comunicación con el servidor.";
                MessageBox.Show($"No se pudo conectar con el servidor:\n{ex.Message}", "Error de red");
            }
            finally
            {
                btnEnviar.Enabled = true;
            }
        }
    }
}