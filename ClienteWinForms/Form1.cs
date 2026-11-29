using System.Net.Http.Json;
using System.Text;
using NucleoCompartido;

namespace ClienteWinForms
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private string _urlBaseServidor = "https://localhost:7004";
        private List<ResultadoDocumento> _ultimosResultados = new List<ResultadoDocumento>();

        public Form1()
        {
            InitializeComponent();
            EstilizarTabla();
        }

        private void EstilizarTabla()
        {
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvResultados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvResultados.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvResultados.ColumnHeadersHeight = 34;
            dgvResultados.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvResultados.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvResultados.RowTemplate.Height = 28;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await ComprobarEstadoServidorAsync();
        }

        // Consulta asíncrona GET para verificar si el servidor REST responde
        private async Task ComprobarEstadoServidorAsync()
        {
            lblEstadoServidor.ForeColor = Color.FromArgb(250, 204, 21);
            lblEstadoServidor.Text = "● Comprobando servidor...";

            try
            {
                var estado = await httpClient.GetFromJsonAsync<EstadoServidor>($"{_urlBaseServidor}/api/analisis/estado");
                if (estado != null)
                {
                    lblEstadoServidor.ForeColor = Color.FromArgb(74, 222, 128);
                    lblEstadoServidor.Text = $"● Online ({estado.Nucleos} núcleos CPU)";
                }
            }
            catch
            {
                lblEstadoServidor.ForeColor = Color.FromArgb(248, 113, 113);
                lblEstadoServidor.Text = "● Servidor desconectado";
            }
        }

        // Abre el formulario modal para cambiar la IP/puerto del servidor
        private async void btnConfigUrl_Click(object sender, EventArgs e)
        {
            using var modal = new FormConfigServidor(_urlBaseServidor);
            if (modal.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(modal.UrlServidor))
            {
                _urlBaseServidor = modal.UrlServidor;
                await ComprobarEstadoServidorAsync();
            }
        }

        private async void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog
            {
                Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar archivo de texto para analizar"
            };

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                lblEstado.Text = "Leyendo archivo desde disco de forma asíncrona...";
                string[] lineas = await File.ReadAllLinesAsync(dialogo.FileName);
                txtEntrada.Lines = lineas;
                lblEstado.Text = $"Archivo cargado ({lineas.Length} líneas): {Path.GetFileName(dialogo.FileName)}";
            }
        }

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

            var lote = new List<string>(2000);
            for (int i = 0; i < 2000; i++)
            {
                lote.Add($"Documento {i + 1}: {plantillas[i % plantillas.Length]}");
            }

            txtEntrada.Lines = lote.ToArray();
            lblEstado.Text = "Lote de 2.000 documentos generado. Pulsa '▶ Analizar' o '📊 Benchmark'.";
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            var lineas = ObtenerLineasValidas();
            if (lineas.Count == 0) return;

            AlternarControlesCarga(true, $"Enviando {lineas.Count} documentos al servidor...");

            try
            {
                var informe = await EnviarPeticionAsync(lineas, chkParalelo.Checked);
                if (informe != null)
                {
                    _ultimosResultados = informe.Resultados;
                    dgvResultados.DataSource = _ultimosResultados;
                    dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    lblEstado.Text = $"Completado en modo {informe.ModoEjecucion} ({informe.NucleosDisponibles} núcleos): " +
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
                AlternarControlesCarga(false);
            }
        }

        // Ejecuta automáticamente Secuencial vs. Paralelo y dibuja las barras comparativas
        private async void btnBenchmark_Click(object sender, EventArgs e)
        {
            var lineas = ObtenerLineasValidas();
            if (lineas.Count == 0) return;

            AlternarControlesCarga(true, "Ejecutando Benchmark: Fase 1/2 (Modo Secuencial en 1 hilo)...");

            try
            {
                var informeSeq = await EnviarPeticionAsync(lineas, usarParalelo: false);

                lblEstado.Text = "Ejecutando Benchmark: Fase 2/2 (Modo Paralelo en todos los núcleos)...";
                var informePar = await EnviarPeticionAsync(lineas, usarParalelo: true);

                if (informeSeq != null && informePar != null)
                {
                    _ultimosResultados = informePar.Resultados;
                    dgvResultados.DataSource = _ultimosResultados;
                    dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    long tSeq = Math.Max(1, informeSeq.TiempoProcesamientoMs);
                    long tPar = Math.Max(1, informePar.TiempoProcesamientoMs);
                    long maxTiempo = Math.Max(tSeq, tPar);

                    // Actualizamos el ancho proporcional de ambas barras visuales (máximo 470 px)
                    pnlBarraSeq.Width = (int)(470.0 * tSeq / maxTiempo);
                    pnlBarraPar.Width = (int)(470.0 * tPar / maxTiempo);

                    double speedup = (double)tSeq / tPar;
                    lblBenchmarkInfo.Text = $"Naranja = Secuencial: {informeSeq.TiempoProcesamientoMs} ms   |   " +
                                            $"Verde = Paralelo ({informePar.NucleosDisponibles} núcleos): {informePar.TiempoProcesamientoMs} ms   |   " +
                                            $"Ganancia: {speedup:F2}x más rápido";

                    lblEstado.Text = $"Benchmark completado sobre {lineas.Count} documentos.";
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error durante el benchmark.";
                MessageBox.Show($"Error de comunicación:\n{ex.Message}", "Error de red");
            }
            finally
            {
                AlternarControlesCarga(false);
            }
        }

        private async Task<RespuestaAnalisis?> EnviarPeticionAsync(List<string> lineas, bool usarParalelo)
        {
            var solicitud = new SolicitudLote
            {
                Textos = lineas,
                UsarParalelismo = usarParalelo,
                PalabraBuscar = txtPalabraClave.Text
            };

            HttpResponseMessage respuesta = await httpClient.PostAsJsonAsync($"{_urlBaseServidor}/api/analisis/procesar", solicitud);
            respuesta.EnsureSuccessStatusCode();
            return await respuesta.Content.ReadFromJsonAsync<RespuestaAnalisis>();
        }

        private async void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (_ultimosResultados.Count == 0)
            {
                MessageBox.Show("No hay resultados en la tabla para exportar.");
                return;
            }

            using SaveFileDialog guardar = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = "InformeAnalisisDistribuido.csv"
            };

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Documento;TotalPalabras;PalabraMasLarga;TopFrecuentes;AparicionesClave");
                foreach (var r in _ultimosResultados)
                {
                    sb.AppendLine($"{r.NumeroDocumento};{r.TotalPalabras};{r.PalabraMasLarga};\"{r.TopPalabrasFrecuentes}\";{r.AparicionesPalabraClave}");
                }

                await File.WriteAllTextAsync(guardar.FileName, sb.ToString(), Encoding.UTF8);
                lblEstado.Text = $"Informe exportado correctamente a {Path.GetFileName(guardar.FileName)}.";
            }
        }

        private List<string> ObtenerLineasValidas()
        {
            var lineas = txtEntrada.Lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
            if (lineas.Count == 0)
            {
                MessageBox.Show("Escribe texto, carga un archivo .txt o pulsa '⚡ Lote (2.000 docs)'.");
            }
            return lineas;
        }

        private void AlternarControlesCarga(bool cargando, string mensaje = "")
        {
            btnEnviar.Enabled = !cargando;
            btnBenchmark.Enabled = !cargando;
            progressBar.Visible = cargando;
            if (!string.IsNullOrEmpty(mensaje)) lblEstado.Text = mensaje;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEntrada.Clear();
            _ultimosResultados.Clear();
            dgvResultados.DataSource = null;
            pnlBarraSeq.Width = 0;
            pnlBarraPar.Width = 0;
            lblBenchmarkInfo.Text = "Comparativa de rendimiento: Pulsa '📊 Benchmark' para medir Secuencial vs. Paralelo.";
            lblEstado.Text = "Listo para enviar peticiones al servidor.";
        }
    }
}