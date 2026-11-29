using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NucleoCompartido;

namespace ServidorAnalisis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalisisController : ControllerBase
    {
        // Endpoint REST accesible mediante GET en: /api/analisis/estado
        [HttpGet("estado")]
        public ActionResult<EstadoServidor> ObtenerEstado()
        {
            return Ok(new EstadoServidor
            {
                Estado = "Online",
                Nucleos = Environment.ProcessorCount,
                Maquina = Environment.MachineName,
                HoraServidor = DateTime.Now.ToString("HH:mm:ss")
            });
        }

        [HttpPost("procesar")]
        public ActionResult<RespuestaAnalisis> ProcesarLote([FromBody] SolicitudLote solicitud)
        {
            if (solicitud?.Textos == null || solicitud.Textos.Count == 0)
                return BadRequest("No se enviaron textos para analizar.");

            var cronometro = Stopwatch.StartNew();
            var resultados = new List<ResultadoDocumento>();
            char[] separadores = { ' ', '\n', '\r', '.', ',', ';', ':', '!', '?' };

            if (solicitud.UsarParalelismo)
            {
                // MODO PARALELO: Data Parallelism + Task Parallelism (3 tareas) + lock
                object cerrojoLista = new object();

                Parallel.ForEach(solicitud.Textos, (texto, estado, indice) =>
                {
                    string[] palabras = texto.Split(separadores, StringSplitOptions.RemoveEmptyEntries);

                    string masLarga = string.Empty;
                    string frecuentes = string.Empty;
                    int apariciones = 0;

                    AnalizadorTexto aLong = new AnalizadorLongitud();
                    AnalizadorTexto aFreq = new AnalizadorFrecuencia();
                    AnalizadorTexto aClave = new AnalizadorPalabraClave(solicitud.PalabraBuscar);

                    Parallel.Invoke(
                        () => { masLarga = aLong.Procesar(palabras); },
                        () => { frecuentes = aFreq.Procesar(palabras); },
                        () => { apariciones = int.Parse(aClave.Procesar(palabras)); }
                    );

                    var doc = new ResultadoDocumento
                    {
                        NumeroDocumento = (int)indice + 1,
                        TotalPalabras = palabras.Length,
                        PalabraMasLarga = masLarga,
                        TopPalabrasFrecuentes = frecuentes,
                        AparicionesPalabraClave = apariciones
                    };

                    lock (cerrojoLista)
                    {
                        resultados.Add(doc);
                    }
                });
            }
            else
            {
                // MODO SECUENCIAL: Un solo hilo procesa documento por documento y tarea por tarea
                for (int i = 0; i < solicitud.Textos.Count; i++)
                {
                    string[] palabras = solicitud.Textos[i].Split(separadores, StringSplitOptions.RemoveEmptyEntries);

                    AnalizadorTexto aLong = new AnalizadorLongitud();
                    AnalizadorTexto aFreq = new AnalizadorFrecuencia();
                    AnalizadorTexto aClave = new AnalizadorPalabraClave(solicitud.PalabraBuscar);

                    resultados.Add(new ResultadoDocumento
                    {
                        NumeroDocumento = i + 1,
                        TotalPalabras = palabras.Length,
                        PalabraMasLarga = aLong.Procesar(palabras),
                        TopPalabrasFrecuentes = aFreq.Procesar(palabras),
                        AparicionesPalabraClave = int.Parse(aClave.Procesar(palabras))
                    });
                }
            }

            cronometro.Stop();
            string modo = solicitud.UsarParalelismo ? "PARALELO" : "SECUENCIAL";

            Console.WriteLine($"[SERVIDOR - {modo}] {solicitud.Textos.Count} docs en {cronometro.ElapsedMilliseconds} ms.");

            return Ok(new RespuestaAnalisis
            {
                Resultados = resultados.OrderBy(r => r.NumeroDocumento).ToList(),
                TiempoProcesamientoMs = cronometro.ElapsedMilliseconds,
                ModoEjecucion = modo,
                NucleosDisponibles = Environment.ProcessorCount
            });
        }
    }
}