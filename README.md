# Sistema Distribuido de Análisis Textual sobre .NET

Aplicación distribuida desarrollada en **C# (.NET)** y **Visual Studio Community** que integra programación orientada a objetos, interfaces gráficas de escritorio (WinForms), servicios web REST *stateless*, programación asíncrona (`async`/`await`) y procesamiento paralelo multinúcleo mediante la **Task Parallel Library (TPL)**.

---

## Arquitectura de la Solución

La solución `SistemaAnalisisDistribuido.sln` está dividida en **tres proyectos desacoplados**:

1. **`NucleoCompartido` (Biblioteca de clases `.dll`):**
   * Contiene los modelos de transferencia de datos (`SolicitudLote`, `ResultadoDocumento`, `RespuestaAnalisis`, `EstadoServidor`) compartidos entre cliente y servidor.
   * Implementa una jerarquía de **POO con herencia y polimorfismo** a partir de la clase abstracta `AnalizadorTexto` y tres clases derivadas (`AnalizadorLongitud`, `AnalizadorFrecuencia` y `AnalizadorPalabraClave`).

2. **`ServidorAnalisis` (ASP.NET Core Web API - Servicio REST):**
   * Expone un servicio web **REST sin estado (*stateless*)** con dos *endpoints*:
     * `GET /api/analisis/estado`: devuelve el estado del nodo y los núcleos de CPU disponibles.
     * `POST /api/analisis/procesar`: recibe lotes de textos en formato JSON y devuelve métricas estadísticas junto con el tiempo exacto de ejecución (`Stopwatch`).
   * Implementa procesamiento paralelo en dos niveles:
     * **Data Parallelism (`Parallel.ForEach`):** reparte los documentos entre los distintos núcleos del procesador.
     * **Task Parallelism (`Parallel.Invoke`):** ejecuta simultáneamente las tres tareas de análisis sobre cada documento.
   * Garantiza la seguridad entre hilos (*thread-safety*) protegiendo la sección crítica con `lock`.

3. **`ClienteWinForms` (Aplicación de escritorio Windows Forms):**
   * Interfaz gráfica tipo *dashboard* que actúa como consumidor del servicio distribuido.
   * Utiliza **programación asíncrona (`async` / `await`)** tanto en llamadas de red (`HttpClient`) como en operaciones de disco (`File.ReadAllLinesAsync` y `File.WriteAllTextAsync`) para evitar el bloqueo del hilo de la interfaz gráfica.
   * Incluye un modo **Benchmark** que ejecuta el mismo lote de forma secuencial (1 hilo) y paralela (multinúcleo) mostrando visualmente la ganancia de velocidad (*speedup*), además de un diálogo modal (`FormConfigServidor`) para cambiar la dirección IP/puerto del servidor en tiempo de ejecución.

---

## Instrucciones de ejecución

1. Clonar el repositorio y abrir `SistemaAnalisisDistribuido.sln` en **Visual Studio**.
2. **Importante:** Antes de abrir `Form1.cs` en vista de diseño, compilar la solución completa (**Compilar -> Compilar solución** o `Ctrl + Shift + B`) para generar el ensamblado `NucleoCompartido.dll`.
3. Verificar en **Propiedades de la solución -> Proyectos de inicio múltiples** que tanto `ServidorAnalisis` como `ClienteWinForms` estén configurados con la acción **Iniciar**.
4. Ejecutar con `F5`.
