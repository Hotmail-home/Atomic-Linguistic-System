using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// Comprehensive logging system for the Atomic Linguistic System
    /// </summary>
    public class Logger
    {
        private readonly string _logDirectory;
        private readonly string _logFilePath;
        private readonly List<LogEntry> _logs;
        private readonly object _lockObject = new object();
        private readonly int _maxLogEntries;
        private LogLevel _minLogLevel;
        
        public event EventHandler<LogEntryEventArgs> LogAdded;
        
        public Logger(string logDirectory = "Logs", LogLevel minLogLevel = LogLevel.Information, int maxLogEntries = 10000)
        {
            _logDirectory = logDirectory;
            _logFilePath = Path.Combine(_logDirectory, $"als_log_{DateTime.Now:yyyyMMdd}.log");
            _logs = new List<LogEntry>();
            _maxLogEntries = maxLogEntries;
            _minLogLevel = minLogLevel;
            
            EnsureLogDirectoryExists();
            LoadExistingLogs();
        }
        
        /// <summary>
        /// Ensure log directory exists
        /// </summary>
        private void EnsureLogDirectoryExists()
        {
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }
        
        /// <summary>
        /// Load existing logs from file
        /// </summary>
        private void LoadExistingLogs()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    string[] lines = File.ReadAllLines(_logFilePath);
                    foreach (string line in lines)
                    {
                        LogEntry entry = ParseLogEntry(line);
                        if (entry != null)
                        {
                            _logs.Add(entry);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If we can't load existing logs, start fresh
                Console.WriteLine($"Warning: Failed to load existing logs: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Parse log entry from string
        /// </summary>
        private LogEntry ParseLogEntry(string line)
        {
            try
            {
                // Expected format: [TIMESTAMP] [LEVEL] [SOURCE] MESSAGE
                string[] parts = line.Split(new[] { "] [" }, StringSplitOptions.None);
                if (parts.Length >= 4)
                {
                    string timestampStr = parts[0].TrimStart('[');
                    string levelStr = parts[1];
                    string sourceStr = parts[2];
                    string message = string.Join("] [", parts.Skip(3)).TrimEnd(']');
                    
                    if (DateTime.TryParse(timestampStr, out DateTime timestamp) &&
                        Enum.TryParse<LogLevel>(levelStr, out LogLevel level))
                    {
                        return new LogEntry
                        {
                            Timestamp = timestamp,
                            Level = level,
                            Source = sourceStr,
                            Message = message
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to parse log entry: {ex.Message}");
            }
            
            return null;
        }
        
        /// <summary>
        /// Log a message
        /// </summary>
        public void Log(LogLevel level, string source, string message, Exception exception = null)
        {
            if (level < _minLogLevel)
                return;
            
            var entry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Source = source,
                Message = message,
                Exception = exception
            };
            
            lock (_lockObject)
            {
                _logs.Add(entry);
                
                // Trim logs if too many entries
                if (_logs.Count > _maxLogEntries)
                {
                    _logs.RemoveAt(0);
                }
                
                // Write to file
                WriteLogToFile(entry);
            }
            
            // Raise event
            LogAdded?.Invoke(this, new LogEntryEventArgs(entry));
        }
        
        /// <summary>
        /// Write log entry to file
        /// </summary>
        private void WriteLogToFile(LogEntry entry)
        {
            try
            {
                string logLine = FormatLogEntry(entry);
                File.AppendAllText(_logFilePath, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Failed to write log to file: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Format log entry as string
        /// </summary>
        private string FormatLogEntry(LogEntry entry)
        {
            string logLine = $"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{entry.Level}] [{entry.Source}] {entry.Message}";
            
            if (entry.Exception != null)
            {
                logLine += Environment.NewLine + $"Exception: {entry.Exception.Message}";
                logLine += Environment.NewLine + $"Stack Trace: {entry.Exception.StackTrace}";
            }
            
            return logLine;
        }
        
        /// <summary>
        /// Log trace message
        /// </summary>
        public void LogTrace(string source, string message)
        {
            Log(LogLevel.Trace, source, message);
        }
        
        /// <summary>
        /// Log debug message
        /// </summary>
        public void LogDebug(string source, string message)
        {
            Log(LogLevel.Debug, source, message);
        }
        
        /// <summary>
        /// Log information message
        /// </summary>
        public void LogInformation(string source, string message)
        {
            Log(LogLevel.Information, source, message);
        }
        
        /// <summary>
        /// Log warning message
        /// </summary>
        public void LogWarning(string source, string message)
        {
            Log(LogLevel.Warning, source, message);
        }
        
        /// <summary>
        /// Log error message
        /// </summary>
        public void LogError(string source, string message, Exception exception = null)
        {
            Log(LogLevel.Error, source, message, exception);
        }
        
        /// <summary>
        /// Log critical message
        /// </summary>
        public void LogCritical(string source, string message, Exception exception = null)
        {
            Log(LogLevel.Critical, source, message, exception);
        }
        
        /// <summary>
        /// Get all logs
        /// </summary>
        public List<LogEntry> GetLogs()
        {
            lock (_lockObject)
            {
                return new List<LogEntry>(_logs);
            }
        }
        
        /// <summary>
        /// Get logs filtered by level
        /// </summary>
        public List<LogEntry> GetLogs(LogLevel level)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Level == level).ToList();
            }
        }
        
        /// <summary>
        /// Get logs filtered by source
        /// </summary>
        public List<LogEntry> GetLogs(string source)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Source.Equals(source, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }
        
        /// <summary>
        /// Get logs filtered by level and source
        /// </summary>
        public List<LogEntry> GetLogs(LogLevel level, string source)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Level == level && 
                                       log.Source.Equals(source, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }
        
        /// <summary>
        /// Get logs in time range
        /// </summary>
        public List<LogEntry> GetLogs(DateTime startTime, DateTime endTime)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Timestamp >= startTime && log.Timestamp <= endTime).ToList();
            }
        }
        
        /// <summary>
        /// Get recent logs
        /// </summary>
        public List<LogEntry> GetRecentLogs(int count = 100)
        {
            lock (_lockObject)
            {
                return _logs.Skip(Math.Max(0, _logs.Count - count)).ToList();
            }
        }
        
        /// <summary>
        /// Get logs since specific time
        /// </summary>
        public List<LogEntry> GetLogsSince(DateTime since)
        {
            lock (_lockObject)
            {
                return _logs.Where(log => log.Timestamp >= since).ToList();
            }
        }
        
        /// <summary>
        /// Clear all logs
        /// </summary>
        public void ClearLogs()
        {
            lock (_lockObject)
            {
                _logs.Clear();
                
                try
                {
                    if (File.Exists(_logFilePath))
                    {
                        File.Delete(_logFilePath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Failed to delete log file: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// Clear logs older than specified date
        /// </summary>
        public void ClearOldLogs(DateTime olderThan)
        {
            lock (_lockObject)
            {
                int removedCount = _logs.RemoveAll(log => log.Timestamp < olderThan);
                
                if (removedCount > 0)
                {
                    // Rewrite log file with remaining logs
                    try
                    {
                        File.WriteAllLines(_logFilePath, _logs.Select(FormatLogEntry));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Warning: Failed to rewrite log file: {ex.Message}");
                    }
                }
            }
        }
        
        /// <summary>
        /// Get log statistics
        /// </summary>
        public LogStatistics GetStatistics()
        {
            lock (_lockObject)
            {
                var stats = new LogStatistics
                {
                    TotalLogs = _logs.Count,
                    TraceCount = _logs.Count(log => log.Level == LogLevel.Trace),
                    DebugCount = _logs.Count(log => log.Level == LogLevel.Debug),
                    InformationCount = _logs.Count(log => log.Level == LogLevel.Information),
                    WarningCount = _logs.Count(log => log.Level == LogLevel.Warning),
                    ErrorCount = _logs.Count(log => log.Level == LogLevel.Error),
                    CriticalCount = _logs.Count(log => log.Level == LogLevel.Critical)
                };
                
                if (_logs.Any())
                {
                    stats.OldestLog = _logs.Min(log => log.Timestamp);
                    stats.NewestLog = _logs.Max(log => log.Timestamp);
                }
                
                // Get source distribution
                stats.SourceDistribution = _logs.GroupBy(log => log.Source)
                                               .ToDictionary(g => g.Key, g => g.Count());
                
                return stats;
            }
        }
        
        /// <summary>
        /// Export logs to file
        /// </summary>
        public bool ExportLogs(string filePath, LogLevel? minLevel = null, string source = null)
        {
            try
            {
                List<LogEntry> logsToExport = GetLogs();
                
                if (minLevel.HasValue)
                {
                    logsToExport = logsToExport.Where(log => log.Level >= minLevel.Value).ToList();
                }
                
                if (!string.IsNullOrEmpty(source))
                {
                    logsToExport = logsToExport.Where(log => log.Source.Equals(source, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                
                string exportContent = string.Join(Environment.NewLine, logsToExport.Select(FormatLogEntry));
                File.WriteAllText(filePath, exportContent);
                
                return true;
            }
            catch (Exception ex)
            {
                LogError("Logger", $"Failed to export logs: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Search logs by message content
        /// </summary>
        public List<LogEntry> SearchLogs(string searchTerm, bool caseSensitive = false)
        {
            lock (_lockObject)
            {
                if (caseSensitive)
                {
                    return _logs.Where(log => log.Message.Contains(searchTerm)).ToList();
                }
                else
                {
                    return _logs.Where(log => log.Message.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }
            }
        }
        
        /// <summary>
        /// Get log file path
        /// </summary>
        public string GetLogFilePath()
        {
            return _logFilePath;
        }
        
        /// <summary>
        /// Get log directory
        /// </summary>
        public string GetLogDirectory()
        {
            return _logDirectory;
        }
        
        /// <summary>
        /// Clean up old log files
        /// </summary>
        public void CleanupOldLogFiles(int daysToKeep = 30)
        {
            try
            {
                var logFiles = Directory.GetFiles(_logDirectory, "als_log_*.log");
                DateTime cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                
                foreach (var logFile in logFiles)
                {
                    var fileInfo = new FileInfo(logFile);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        fileInfo.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("Logger", $"Failed to cleanup old log files: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Set minimum log level
        /// </summary>
        public void SetMinLogLevel(LogLevel level)
        {
            _minLogLevel = level;
        }
        
        /// <summary>
        /// Get current minimum log level
        /// </summary>
        public LogLevel GetMinLogLevel()
        {
            return _minLogLevel;
        }
    }
    
    /// <summary>
    /// Log entry
    /// </summary>
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string Source { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Exception Exception { get; set; }
        
        public override string ToString()
        {
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level}] [{Source}] {Message}";
        }
    }
    
    /// <summary>
    /// Log levels
    /// </summary>
    public enum LogLevel
    {
        Trace = 0,
        Debug = 1,
        Information = 2,
        Warning = 3,
        Error = 4,
        Critical = 5
    }
    
    /// <summary>
    /// Event arguments for log entry
    /// </summary>
    public class LogEntryEventArgs : EventArgs
    {
        public LogEntry LogEntry { get; }
        
        public LogEntryEventArgs(LogEntry logEntry)
        {
            LogEntry = logEntry;
        }
    }
    
    /// <summary>
    /// Log statistics
    /// </summary>
    public class LogStatistics
    {
        public int TotalLogs { get; set; }
        public int TraceCount { get; set; }
        public int DebugCount { get; set; }
        public int InformationCount { get; set; }
        public int WarningCount { get; set; }
        public int ErrorCount { get; set; }
        public int CriticalCount { get; set; }
        public DateTime? OldestLog { get; set; }
        public DateTime? NewestLog { get; set; }
        public Dictionary<string, int> SourceDistribution { get; set; } = new Dictionary<string, int>();
        
        public double GetErrorRate()
        {
            return TotalLogs > 0 ? (double)(ErrorCount + CriticalCount) / TotalLogs * 100 : 0;
        }
        
        public Dictionary<LogLevel, int> GetLevelDistribution()
        {
            return new Dictionary<LogLevel, int>
            {
                { LogLevel.Trace, TraceCount },
                { LogLevel.Debug, DebugCount },
                { LogLevel.Information, InformationCount },
                { LogLevel.Warning, WarningCount },
                { LogLevel.Error, ErrorCount },
                { LogLevel.Critical, CriticalCount }
            };
        }
    }
    
    /// <summary>
    /// Static logger instance for easy access
    /// </summary>
    public static class StaticLogger
    {
        private static Logger _instance;
        
        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Logger();
                }
                return _instance;
            }
            set
            {
                _instance = value;
            }
        }
        
        public static event EventHandler<LogEntryEventArgs> OnLogAdded
        {
            add { Instance.LogAdded += value; }
            remove { Instance.LogAdded -= value; }
        }
        
        public static void LogTrace(string source, string message) => Instance.LogTrace(source, message);
        public static void LogDebug(string source, string message) => Instance.LogDebug(source, message);
        public static void LogInformation(string source, string message) => Instance.LogInformation(source, message);
        public static void LogWarning(string source, string message) => Instance.LogWarning(source, message);
        public static void LogError(string source, string message, Exception exception = null) => Instance.LogError(source, message, exception);
        public static void LogCritical(string source, string message, Exception exception = null) => Instance.LogCritical(source, message, exception);
        
        // Convenience methods with shorter names
        public static void Info(string message) => Instance.LogInformation("Program", message);
        public static void Warning(string message) => Instance.LogWarning("Program", message);
        public static void Error(string message) => Instance.LogError("Program", message);
        public static void Error(string message, Exception exception) => Instance.LogError("Program", message, exception);
        
        // Initialize method
        public static void Initialize()
        {
            // Force creation of the instance
            if (_instance == null)
            {
                _instance = new Logger();
            }
        }
    }
}