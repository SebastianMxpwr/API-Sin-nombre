using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationalManagement.Logger
{
    public class LoggerManager : ILoggerManager
    {
        private const string _logName = "API_Sin_Nombre";
        private const string _sourceName = "APISinNombre";
        private readonly ILogger<LoggerManager> _consoleLogger;
        public LoggerManager(ILogger<LoggerManager> consoleLogger)
        {
            _consoleLogger = consoleLogger;

            // INTENTO DE CREACIÓN AUTOMÁTICA (Requiere Admin la primera vez)
            CheckAndCreateSource();
        }

        public void LogDebug(string message)
        {
            _consoleLogger.LogDebug(message);
        }

        public void LogError(string message, Exception ex = null)
        {
            string fullMessage = message;
            if (ex != null)
            {
                fullMessage += $"\nError Details: {ex.Message}\nStack Trace: {ex.StackTrace}";
            }

            _consoleLogger.LogError(ex, message);
            WriteToEventLog(fullMessage, EventLogEntryType.Error);
        }

        public void LogInfo(string message)
        {
            _consoleLogger.LogInformation(message);

            WriteToEventLog(message, EventLogEntryType.Information);
        }

        public void LogWarn(string message)
        {
            _consoleLogger.LogWarning(message);
            WriteToEventLog(message, EventLogEntryType.Warning);
        }


        private void WriteToEventLog(string message, EventLogEntryType type)
        {
            try
            {
                // Usamos el constructor directo como en tu ejemplo "Titan"
                using (EventLog eventLog = new EventLog(_logName))
                {
                    eventLog.Source = _sourceName;
                    // El ID 100 es arbitrario, puedes poner códigos por tipo de evento
                    eventLog.WriteEntry(message, type, 100, 1);
                }
            }
            catch (Exception ex)
            {
                // Si falla escribir en el log de Windows (permisos, etc), 
                // al menos que salga en la consola
                _consoleLogger.LogError($"FALLO CRITICO AL ESCRIBIR EN EVENT VIEWER: {ex.Message}");
            }
        }

        private void CheckAndCreateSource()
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    // Si no existe la fuente, intenta crearla.
                    // ESTO ES LO QUE REQUIERE "EJECUTAR COMO ADMIN" LA PRIMERA VEZ
                    if (!EventLog.SourceExists(_sourceName))
                    {
                        EventSourceCreationData creationData = new EventSourceCreationData(_sourceName, _logName);
                        EventLog.CreateEventSource(creationData);
                        _consoleLogger.LogInformation("¡Fuente de EventLog Creada Exitosamente!");
                    }
                }
            }
            catch (System.Security.SecurityException ex)
            {

                _consoleLogger.LogWarning("⚠️ No se pudo verificar/crear el EventLog. Ejecuta Visual Studio como ADMINISTRADOR una vez para solucionarlo.");
                throw new InvalidOperationException("No se pudo crear la fuente de EventLog. Ejecuta Visual Studio como ADMINISTRADOR una vez para solucionarlo.", ex);
            }
        }
    }
}
