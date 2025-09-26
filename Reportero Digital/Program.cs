using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReporteroDigitalIA
{
    // Excepción personalizada para manejar fallos de conectividad con servidores
    public class ServidorNoDisponibleException : Exception
    {
        public ServidorNoDisponibleException(string mensaje) : base(mensaje) { }
    }

    // Clase principal que maneja todas las operaciones del reportero digital
    public class Reportero
    {
        // Evento que se dispara cuando el reporte completo está listo para publicar
        public event Action<string> ReporteListo;

        // Evento para reportar el progreso de las descargas en tiempo real
        public event Action<int> ProgresoDescarga;

        /// <summary>
        /// Descarga asíncrona del texto principal del artículo desde el servidor de contenido
        /// Simula una operación de red que puede fallar ocasionalmente
        /// </summary>
        /// <returns>Texto del artículo sobre IA</returns>
        public async Task<string> DownloadArticleTextAsync()
        {
            Console.WriteLine("🤖 Iniciando descarga del análisis de IA desde el servidor neuronal...");

            // Simula el tiempo de descarga de contenido desde un servidor remoto
            await Task.Delay(2000);

            // Simula fallos aleatorios de conectividad (30% probabilidad de fallo)
            Random rnd = new Random();
            if (rnd.Next(1, 4) == 1)
            {
                throw new ServidorNoDisponibleException(
                    "❌ La red neuronal principal no responde. Los servidores de IA están experimentando sobrecarga.");
            }

            // Retorna contenido simulado sobre avances en IA
            return "🧠 AVANCES EN INTELIGENCIA ARTIFICIAL: Los últimos desarrollos en redes neuronales profundas han " +
                   "revolucionado el procesamiento de lenguaje natural. Los nuevos modelos de IA generativa pueden " +
                   "crear contenido indistinguible del humano, mientras que los sistemas de aprendizaje automático " +
                   "continúan mejorando su capacidad para resolver problemas complejos en tiempo real. Esta tecnología " +
                   "está transformando industrias desde la medicina hasta la educación, prometiendo un futuro donde " +
                   "la colaboración humano-IA será la norma en la innovación tecnológica.";
        }

        /// <summary>
        /// Descarga asíncrona de URLs de imágenes relacionadas con el artículo
        /// Incluye reporte de progreso para mejorar la experiencia del usuario
        /// </summary>
        /// <returns>Lista de URLs de imágenes</returns>
        public async Task<List<string>> DownloadImageUrlsAsync()
        {
            Console.WriteLine("📸 Accediendo al banco de imágenes de IA...");

            // Simula descarga progresiva con reportes de estado
            for (int progreso = 0; progreso <= 100; progreso += 20)
            {
                // Invoca el evento de progreso para notificar el avance
                ProgresoDescarga?.Invoke(progreso);
                await Task.Delay(600); // Simula tiempo de procesamiento de cada lote de imágenes
            }

            // Retorna una colección de imágenes temáticas de IA
            return new List<string>
            {
                "🖼️ neural_network_visualization.jpg",
                "🤖 ai_robot_collaboration.png",
                "📊 machine_learning_graphs.jpg",
                "🧬 deep_learning_architecture.png"
            };
        }

        /// <summary>
        /// Analiza el texto del artículo para extraer la palabra clave más relevante
        /// Simula procesamiento de CPU intensivo usando técnicas de NLP
        /// </summary>
        /// <param name="textoArticulo">Texto completo del artículo a analizar</param>
        /// <returns>Palabra clave identificada por el algoritmo</returns>
        public async Task<string> AnalyzeKeywordAsync(string textoArticulo)
        {
            Console.WriteLine("🔍 Analizando contenido con algoritmos de procesamiento de lenguaje natural...");

            // Simula el tiempo de procesamiento para análisis semántico
            await Task.Delay(1500);

            // En un escenario real, aquí se ejecutarían algoritmos de NLP
            // Para la simulación, retornamos una palabra clave relevante
            return "💡 Palabra Clave Identificada: INTELIGENCIA_ARTIFICIAL";
        }

        /// <summary>
        /// Método que dispara el evento de finalización del reporte
        /// Notifica a todos los suscriptores que el artículo está completo
        /// </summary>
        /// <param name="tituloReporte">Título del reporte completado</param>
        public void NotificarReporteListo(string tituloReporte)
        {
            // Invoca el evento con el título del reporte
            ReporteListo?.Invoke($"📰 El reporte '{tituloReporte}' está listo para publicar en la plataforma digital");
        }
    }

    public class Program
    {
        public static async Task Main(string[] args)
        {
            // Crear instancia del reportero digital
            var reportero = new Reportero();

            Console.WriteLine("🚀 INICIANDO SISTEMA DE REPORTERO DIGITAL IA");
            Console.WriteLine(new string('=', 50));

            try
            {
                // Configurar suscripción al evento de progreso
                // Esta lambda se ejecuta cada vez que se reporta progreso en las descargas
                reportero.ProgresoDescarga += (progreso) =>
                {
                    Console.Write($"\r⏳ Progreso de descarga: {progreso}% ");
                    if (progreso == 100) Console.WriteLine("✅ ¡Completado!");
                };

                // Configurar suscripción al evento de reporte listo
                // Esta lambda se ejecuta cuando el artículo completo está preparado
                reportero.ReporteListo += (mensaje) =>
                {
                    Console.WriteLine($"\n🎉 {mensaje}");
                    Console.WriteLine("📤 Enviando notificación al equipo editorial...");
                };

                Console.WriteLine("\n📥 Iniciando descargas paralelas...");

                // PARALELIZACIÓN: Iniciar descargas simultáneas para optimizar tiempo
                // Estas tareas se ejecutan concurrentemente, no secuencialmente
                var tareaTexto = reportero.DownloadArticleTextAsync();
                var tareaImagenes = reportero.DownloadImageUrlsAsync();

                Console.WriteLine("⚡ Procesando texto e imágenes simultáneamente...");

                // Esperar a que AMBAS descargas terminen antes de continuar
                // Task.WhenAll es crucial para la sincronización
                await Task.WhenAll(tareaTexto, tareaImagenes);

                Console.WriteLine("\n" + new string('=', 50));
                Console.WriteLine("📋 ENSAMBLANDO ARTÍCULO FINAL");
                Console.WriteLine(new string('=', 50));

                // Obtener resultados de las tareas completadas
                var textoArticulo = await tareaTexto;
                var imagenesArticulo = await tareaImagenes;

                // Mostrar el contenido del artículo
                Console.WriteLine("\n📖 CONTENIDO DEL ARTÍCULO:");
                Console.WriteLine(textoArticulo);

                Console.WriteLine("\n🖼️ RECURSOS VISUALES INCLUIDOS:");
                foreach (var imagen in imagenesArticulo)
                {
                    Console.WriteLine($"   • {imagen}");
                }

                // ANÁLISIS SECUENCIAL: El análisis de palabras clave requiere el texto completo
                // Por eso se ejecuta DESPUÉS de que el texto esté disponible
                var palabraClave = await reportero.AnalyzeKeywordAsync(textoArticulo);
                Console.WriteLine($"\n🎯 {palabraClave}");

                Console.WriteLine("\n" + new string('=', 50));
                Console.WriteLine("✨ ARTÍCULO ENSAMBLADO EXITOSAMENTE");
                Console.WriteLine(new string('=', 50));

                // Disparar evento de finalización
                reportero.NotificarReporteListo("Avances en Inteligencia Artificial 2025");

            }
            // Manejo específico de errores de conectividad
            catch (ServidorNoDisponibleException ex)
            {
                Console.WriteLine($"\n🚨 ERROR DE CONECTIVIDAD: {ex.Message}");
                Console.WriteLine("🔄 Reintentando en unos momentos... o contacte al administrador del sistema.");
            }
            // Manejo de cualquier otra excepción imprevista
            catch (Exception ex)
            {
                Console.WriteLine($"\n💥 ERROR INESPERADO DEL SISTEMA: {ex.Message}");
                Console.WriteLine("📞 Por favor, contacte al soporte técnico.");
            }
            finally
            {
                Console.WriteLine("\n🏁 Sesión del Reportero Digital finalizada.");
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}