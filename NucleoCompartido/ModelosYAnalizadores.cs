namespace NucleoCompartido
{
    // 1. DTO DE ENTRADA: Incluye el modo de ejecución y la palabra a buscar
    public class SolicitudLote
    {
        public List<string> Textos { get; set; } = new List<string>();
        public bool UsarParalelismo { get; set; } = true;
        public string PalabraBuscar { get; set; } = "sistemas";
    }

    // 2. DTO DE RESULTADO POR DOCUMENTO
    public class ResultadoDocumento
    {
        public int NumeroDocumento { get; set; }
        public int TotalPalabras { get; set; }
        public string PalabraMasLarga { get; set; } = string.Empty;
        public string TopPalabrasFrecuentes { get; set; } = string.Empty;
        public int AparicionesPalabraClave { get; set; }
    }

    // 3. DTO DE RESPUESTA GLOBAL: Devuelve los resultados y las métricas del servidor
    public class RespuestaAnalisis
    {
        public List<ResultadoDocumento> Resultados { get; set; } = new List<ResultadoDocumento>();
        public long TiempoProcesamientoMs { get; set; }
        public string ModoEjecucion { get; set; } = string.Empty;
        public int NucleosDisponibles { get; set; }
    }

    // 4. CLASE BASE ABSTRACTA (POO - Herencia y Polimorfismo)
    public abstract class AnalizadorTexto
    {
        public string NombreTarea { get; protected set; }

        protected AnalizadorTexto(string nombre)
        {
            NombreTarea = nombre;
        }

        public abstract string Procesar(string[] palabras);
    }

    // CLASE DERIVADA 1: Palabra más larga
    public class AnalizadorLongitud : AnalizadorTexto
    {
        public AnalizadorLongitud() : base("Palabra más larga") { }

        public override string Procesar(string[] palabras)
        {
            if (palabras.Length == 0) return "-";
            return palabras.OrderByDescending(w => w.Length).First();
        }
    }

    // CLASE DERIVADA 2: Palabras frecuentes
    public class AnalizadorFrecuencia : AnalizadorTexto
    {
        public AnalizadorFrecuencia() : base("Frecuencia") { }

        public override string Procesar(string[] palabras)
        {
            var top = palabras
                .Where(w => w.Length > 4)
                .GroupBy(w => w.ToLower())
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => $"{g.Key} ({g.Count()})");

            return string.Join(", ", top);
        }
    }

    // CLASE DERIVADA 3: Conteo de palabra clave específica
    public class AnalizadorPalabraClave : AnalizadorTexto
    {
        private readonly string _termino;

        public AnalizadorPalabraClave(string termino) : base("Conteo de término")
        {
            _termino = termino?.Trim() ?? string.Empty;
        }

        public override string Procesar(string[] palabras)
        {
            if (string.IsNullOrEmpty(_termino)) return "0";
            int conteo = palabras.Count(w => w.Equals(_termino, StringComparison.OrdinalIgnoreCase));
            return conteo.ToString();
        }
    }
    // 5. DTO DE ESTADO DEL SERVIDOR (para comprobar conexión y núcleos desde el cliente)
    public class EstadoServidor
    {
        public string Estado { get; set; } = string.Empty;
        public int Nucleos { get; set; }
        public string Maquina { get; set; } = string.Empty;
        public string HoraServidor { get; set; } = string.Empty;
    }
}