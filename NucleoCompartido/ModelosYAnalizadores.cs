namespace NucleoCompartido
{
    // 1. MODELOS DE DATOS (DTOs): Paquetes de información que viajarán por la red
    public class SolicitudLote
    {
        public List<string> Textos { get; set; } = new List<string>();
    }

    public class ResultadoDocumento
    {
        public int NumeroDocumento { get; set; }
        public int TotalPalabras { get; set; }
        public string PalabraMasLarga { get; set; } = string.Empty;
        public string TopPalabrasFrecuentes { get; set; } = string.Empty;
    }

    // 2. POO: CLASE BASE ABSTRACTA (Herencia y Polimorfismo)
    public abstract class AnalizadorTexto
    {
        public string NombreTarea { get; protected set; }

        protected AnalizadorTexto(string nombre)
        {
            NombreTarea = nombre;
        }

        // Método abstracto: obliga a cada clase hija a implementar su propia lógica
        public abstract string Procesar(string[] palabras);
    }

    // 3. CLASE DERIVADA 1: Hereda de AnalizadorTexto
    public class AnalizadorLongitud : AnalizadorTexto
    {
        public AnalizadorLongitud() : base("Palabra más larga") { }

        public override string Procesar(string[] palabras)
        {
            if (palabras.Length == 0) return "-";
            return palabras.OrderByDescending(w => w.Length).First();
        }
    }

    // 4. CLASE DERIVADA 2: Hereda de AnalizadorTexto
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
}