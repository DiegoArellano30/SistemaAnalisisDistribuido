using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NucleoCompartido;

namespace ServidorAnalisis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalisisController : ControllerBase
    {
        // Endpoint REST accesible mediante POST en: /api/analisis/procesar
        [HttpPost("procesar")]
        public ActionResult<List<ResultadoDocumento>> ProcesarLote([FromBody] SolicitudLote solicitud)
        {
            if (solicitud?.Textos == null || solicitud.Textos.Count == 0)
                return BadRequest("No se enviaron textos para analizar.");

            var cronometro = Stopwatch.StartNew();
            var resultados = new List<ResultadoDocumento>();
            object cerrojoLista = new object(); // Objeto testigo para exclusión mutua

            // 1. DATA PARALLELISM: Reparte cada texto en hilos distintos del procesador
            Parallel.ForEach(solicitud.Textos, (texto, estado, indice) =>
            {
                string[] palabras = texto.Split(
                    new[] { ' ', '\n', '\r', '.', ',', ';', ':', '!', '?' },
                    StringSplitOptions.RemoveEmptyEntries);

                string masLarga = string.Empty;
                string frecuentes = string.Empty;

                // Polimorfismo: usamos la clase base abstracta de NucleoCompartido
                AnalizadorTexto analizadorLong = new AnalizadorLongitud();
                AnalizadorTexto analizadorFreq = new AnalizadorFrecuencia();

                // 2. TASK PARALLELISM: Lanza tareas de análisis independientes a la vez
                Parallel.Invoke(
                    () => { masLarga = analizadorLong.Procesar(palabras); },
                    () => { frecuentes = analizadorFreq.Procesar(palabras); }
                );

                var resultadoDoc = new ResultadoDocumento
                {
                    NumeroDocumento = (int)indice + 1,
                    TotalPalabras = palabras.Length,
                    PalabraMasLarga = masLarga,
                    TopPalabrasFrecuentes = frecuentes
                };

                // 3. SINCRONIZACIÓN: Protege la sección crítica al escribir en la lista compartida
                lock (cerrojoLista)
                {
                    resultados.Add(resultadoDoc);
                }
            });

            cronometro.Stop();
            Console.WriteLine($"[SERVIDOR] Lote de {solicitud.Textos.Count} textos procesado en {cronometro.ElapsedMilliseconds} ms.");

            // Ordenamos por número de documento antes de devolver la respuesta HTTP 200 OK
            return Ok(resultados.OrderBy(r => r.NumeroDocumento).ToList());
        }
    }
}