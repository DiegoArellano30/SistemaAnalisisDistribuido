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

        // Lectura asíncrona de archivos desde disco sin bloquear la interfaz gráfica
        private async void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog
            {
                Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar archivo de texto para analizar"
            };

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                lblEstado.Text = "Leyendo archivo desde el disco de forma asíncrona...";
                string[] lineas = await File.ReadAllLinesAsync(dialogo.FileName);
                txtEntrada.Lines = lineas;
                lblEstado.Text = $"Archivo cargado ({lineas.Length} líneas): {Path.GetFileName(dialogo.FileName)}";
            }
        }

        // Genera 1500 documentos para comprobar la ganancia de velocidad en paralelo
        private void btnLoteMasivo_Click(object sender, EventArgs e)
        {
            string[] plantillas =
            {
                "Los sistemas distribuidos conectan computadoras independientes mediante mensajes en red para ofrecer transparencia al usuario.",
                "La programacion asincrona con async y await evita bloquear el hilo principal de la interfaz grafica durante esperas de red y disco.",
                "El paralelismo de datos y tareas aprovecha todos los nucleos del procesador mediante Parallel ForEach y Parallel Invoke en C#.",
                "Las arquitecturas orientadas a servicios SOA y REST desacoplan el cliente del servidor mediante contratos stateless sobre HTTP.",
                "El ecosistema .NET compila el codigo a lenguaje intermedio CIL gestionado por el Common Language Runtime para compartir bibliotecas."
            };

            var lote = new List<string>(1500);
            for (int i = 0; i < 1500; i++)
            {
                lote.Add($"Documento {i + 1}: {plantillas[i % plantillas.Length]}");
            }

            txtEntrada.Lines = lote.ToArray();
            lblEstado.Text = "Lote masivo de 1500 documentos generado. Prueba Modo Secuencial vs. Paralelo.";
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            var lineas = txtEntrada.Lines
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            if (lineas.Count == 0)
            {
                MessageBox.Show("Escribe texto, carga un archivo .txt o genera un lote masivo.");
                return;
            }

            btnEnviar.Enabled = false;
            lblEstado.Text = $"Enviando {lineas.Count} documentos al servidor distribuido...";

            try
            {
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
                                     $"{informe.Resultados.Count} docs procesados en {informe.TiempoProcesamientoMs} ms.";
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

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEntrada.Clear();
            dgvResultados.DataSource = null;
            lblEstado.Text = "Listo para enviar";
        }
    }
}