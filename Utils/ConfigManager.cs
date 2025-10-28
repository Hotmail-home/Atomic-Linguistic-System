using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// Configuration manager for the Atomic Linguistic System
    /// </summary>
    public class ConfigManager
    {
        private readonly string _configFilePath;
        private ALSConfiguration _configuration;
        private readonly object _lockObject = new object();
        
        public event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;
        
        public ConfigManager(string configFilePath = "config.json")
        {
            _configFilePath = configFilePath;
            _configuration = LoadConfiguration();
        }
        
        /// <summary>
        /// Load configuration from file
        /// </summary>
        private ALSConfiguration LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    string json = File.ReadAllText(_configFilePath);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        WriteIndented = true
                    };
                    
                    var config = JsonSerializer.Deserialize<ALSConfiguration>(json, options);
                    return config ?? CreateDefaultConfiguration();
                }
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to load configuration: {ex.Message}", ex);
            }
            
            return CreateDefaultConfiguration();
        }
        
        /// <summary>
        /// Create default configuration
        /// </summary>
        private ALSConfiguration CreateDefaultConfiguration()
        {
            return new ALSConfiguration
            {
                // Processing settings
                EnableQuantumProcessing = true,
                EnableRelativisticProcessing = true,
                EnableGoldenRatioOptimization = true,
                EnableSpellCorrection = true,
                
                // Thresholds and limits
                QuantumThreshold = 0.5,
                CorrectionThreshold = 0.7,
                InteractionThreshold = 0.3,
                MaxQuantumStates = 10,
                MaxInteractionDistance = 10,
                MaxSuggestions = 5,
                MaxLogEntries = 10000,
                
                // Golden ratio settings
                TargetGoldenRatio = 1.618033988749895,
                GoldenRatioTolerance = 0.1,
                MaxOptimizationIterations = 100,
                
                // Training settings
                PreventDuplicates = true,
                AutoSave = true,
                IncrementalTraining = true,
                MaxTrainingFileSize = 100 * 1024 * 1024, // 100MB
                
                // Language settings
                DefaultLanguage = "Mixed",
                SupportedLanguages = new List<string> { "Arabic", "English", "French", "German", "Spanish", "Chinese", "Mixed" },
                EnableAutoLanguageDetection = true,
                
                // File paths
                DataDirectory = "Data",
                LogDirectory = "Logs",
                BackupDirectory = "Data/Backup",
                TempDirectory = "Data/Temp",
                
                // UI settings
                Theme = "Default",
                FontSize = 12,
                FontFamily = "Segoe UI",
                EnableAnimations = true,
                AutoRefreshInterval = 5000, // 5 seconds
                
                // Performance settings
                MaxConcurrentProcesses = 4,
                CacheSize = 1000,
                EnableCaching = true,
                MemoryLimit = 1024 * 1024 * 1024, // 1GB
                
                // Logging settings
                LogLevel = "Information",
                EnableFileLogging = true,
                EnableConsoleLogging = true,
                LogRetentionDays = 30,
                
                // Network settings (for web scraping)
                EnableWebScraping = true,
                RequestTimeout = 30000, // 30 seconds
                MaxConcurrentRequests = 5,
                UserAgent = "AtomicLinguisticSystem/1.0",
                
                // Security settings
                EnableEncryption = false,
                EncryptionKey = "",
                EnableBackup = true,
                BackupInterval = 24, // hours
                
                // Advanced settings
                EnableExperimentalFeatures = false,
                DebugMode = false,
                ProfilingEnabled = false,
                
                // Metadata
                Version = "1.0.0",
                CreatedAt = DateTime.Now,
                LastModified = DateTime.Now,
                ConfigurationId = Guid.NewGuid().ToString()
            };
        }
        
        /// <summary>
        /// Save configuration to file
        /// </summary>
        public bool SaveConfiguration()
        {
            try
            {
                lock (_lockObject)
                {
                    _configuration.LastModified = DateTime.Now;
                    
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        WriteIndented = true
                    };
                    
                    string json = JsonSerializer.Serialize(_configuration, options);
                    File.WriteAllText(_configFilePath, json);
                    
                    StaticLogger.LogInformation("ConfigManager", "Configuration saved successfully");
                    return true;
                }
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to save configuration: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Get configuration
        /// </summary>
        public ALSConfiguration GetConfiguration()
        {
            lock (_lockObject)
            {
                return _configuration.Clone();
            }
        }
        
        /// <summary>
        /// Update configuration
        /// </summary>
        public bool UpdateConfiguration(ALSConfiguration newConfiguration)
        {
            try
            {
                lock (_lockObject)
                {
                    var oldConfig = _configuration.Clone();
                    _configuration = newConfiguration.Clone();
                    _configuration.LastModified = DateTime.Now;
                    
                    if (SaveConfiguration())
                    {
                        ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs(oldConfig, _configuration));
                        StaticLogger.LogInformation("ConfigManager", "Configuration updated successfully");
                        return true;
                    }
                    
                    // Revert if save failed
                    _configuration = oldConfig;
                    return false;
                }
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to update configuration: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Update specific configuration property
        /// </summary>
        public bool UpdateProperty<T>(string propertyName, T value)
        {
            try
            {
                lock (_lockObject)
                {
                    var property = typeof(ALSConfiguration).GetProperty(propertyName);
                    if (property != null && property.CanWrite)
                    {
                        var oldValue = property.GetValue(_configuration);
                        property.SetValue(_configuration, value);
                        _configuration.LastModified = DateTime.Now;
                        
                        if (SaveConfiguration())
                        {
                            StaticLogger.LogInformation("ConfigManager", $"Property '{propertyName}' updated from '{oldValue}' to '{value}'");
                            return true;
                        }
                        
                        // Revert if save failed
                        property.SetValue(_configuration, oldValue);
                        return false;
                    }
                    
                    StaticLogger.LogWarning("ConfigManager", $"Property '{propertyName}' not found or is read-only");
                    return false;
                }
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to update property '{propertyName}': {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Get configuration property value
        /// </summary>
        public T GetProperty<T>(string propertyName, T defaultValue = default(T))
        {
            try
            {
                lock (_lockObject)
                {
                    var property = typeof(ALSConfiguration).GetProperty(propertyName);
                    if (property != null && property.CanRead)
                    {
                        return (T)property.GetValue(_configuration);
                    }
                    
                    StaticLogger.LogWarning("ConfigManager", $"Property '{propertyName}' not found");
                    return defaultValue;
                }
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to get property '{propertyName}': {ex.Message}", ex);
                return defaultValue;
            }
        }
        
        /// <summary>
        /// Reset configuration to defaults
        /// </summary>
        public bool ResetToDefaults()
        {
            try
            {
                var defaultConfig = CreateDefaultConfiguration();
                return UpdateConfiguration(defaultConfig);
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to reset configuration: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Export configuration to file
        /// </summary>
        public bool ExportConfiguration(string filePath)
        {
            try
            {
                lock (_lockObject)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        WriteIndented = true
                    };
                    
                    string json = JsonSerializer.Serialize(_configuration, options);
                    File.WriteAllText(filePath, json);
                    
                    StaticLogger.LogInformation("ConfigManager", $"Configuration exported to {filePath}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to export configuration: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Import configuration from file
        /// </summary>
        public bool ImportConfiguration(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    StaticLogger.LogError("ConfigManager", $"Configuration file not found: {filePath}");
                    return false;
                }
                
                string json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var importedConfig = JsonSerializer.Deserialize<ALSConfiguration>(json, options);
                if (importedConfig != null)
                {
                    importedConfig.LastModified = DateTime.Now;
                    return UpdateConfiguration(importedConfig);
                }
                
                StaticLogger.LogError("ConfigManager", "Failed to deserialize imported configuration");
                return false;
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to import configuration: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Validate configuration
        /// </summary>
        public List<string> ValidateConfiguration()
        {
            List<string> errors = new List<string>();
            
            try
            {
                lock (_lockObject)
                {
                    // Validate thresholds
                    if (_configuration.QuantumThreshold < 0 || _configuration.QuantumThreshold > 1)
                        errors.Add("QuantumThreshold must be between 0 and 1");
                    
                    if (_configuration.CorrectionThreshold < 0 || _configuration.CorrectionThreshold > 1)
                        errors.Add("CorrectionThreshold must be between 0 and 1");
                    
                    if (_configuration.InteractionThreshold < 0 || _configuration.InteractionThreshold > 1)
                        errors.Add("InteractionThreshold must be between 0 and 1");
                    
                    // Validate limits
                    if (_configuration.MaxQuantumStates <= 0)
                        errors.Add("MaxQuantumStates must be greater than 0");
                    
                    if (_configuration.MaxSuggestions <= 0)
                        errors.Add("MaxSuggestions must be greater than 0");
                    
                    if (_configuration.MaxLogEntries <= 0)
                        errors.Add("MaxLogEntries must be greater than 0");
                    
                    // Validate golden ratio
                    if (_configuration.TargetGoldenRatio <= 0)
                        errors.Add("TargetGoldenRatio must be greater than 0");
                    
                    if (_configuration.GoldenRatioTolerance < 0)
                        errors.Add("GoldenRatioTolerance must be non-negative");
                    
                    // Validate file paths
                    if (string.IsNullOrEmpty(_configuration.DataDirectory))
                        errors.Add("DataDirectory cannot be empty");
                    
                    if (string.IsNullOrEmpty(_configuration.LogDirectory))
                        errors.Add("LogDirectory cannot be empty");
                    
                    // Validate performance settings
                    if (_configuration.MaxConcurrentProcesses <= 0)
                        errors.Add("MaxConcurrentProcesses must be greater than 0");
                    
                    if (_configuration.CacheSize < 0)
                        errors.Add("CacheSize must be non-negative");
                    
                    if (_configuration.MemoryLimit <= 0)
                        errors.Add("MemoryLimit must be greater than 0");
                    
                    // Validate network settings
                    if (_configuration.RequestTimeout <= 0)
                        errors.Add("RequestTimeout must be greater than 0");
                    
                    if (_configuration.MaxConcurrentRequests <= 0)
                        errors.Add("MaxConcurrentRequests must be greater than 0");
                    
                    // Validate log level
                    if (!Enum.TryParse<Utils.LogLevel>(_configuration.LogLevel, out _))
                        errors.Add($"Invalid LogLevel: {_configuration.LogLevel}");
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Validation error: {ex.Message}");
            }
            
            return errors;
        }
        
        /// <summary>
        /// Get configuration summary
        /// </summary>
        public string GetConfigurationSummary()
        {
            lock (_lockObject)
            {
                return $"Version: {_configuration.Version}\n" +
                       $"Created: {_configuration.CreatedAt:yyyy-MM-dd HH:mm:ss}\n" +
                       $"Last Modified: {_configuration.LastModified:yyyy-MM-dd HH:mm:ss}\n" +
                       $"Data Directory: {_configuration.DataDirectory}\n" +
                       $"Log Level: {_configuration.LogLevel}\n" +
                       $"Quantum Processing: {_configuration.EnableQuantumProcessing}\n" +
                       $"Relativistic Processing: {_configuration.EnableRelativisticProcessing}\n" +
                       $"Golden Ratio Optimization: {_configuration.EnableGoldenRatioOptimization}\n" +
                       $"Spell Correction: {_configuration.EnableSpellCorrection}\n" +
                       $"Default Language: {_configuration.DefaultLanguage}";
            }
        }
        
        /// <summary>
        /// Backup current configuration
        /// </summary>
        public bool BackupConfiguration()
        {
            try
            {
                string backupFileName = $"config_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                string backupPath = Path.Combine(_configuration.BackupDirectory, backupFileName);
                
                // Ensure backup directory exists
                Directory.CreateDirectory(_configuration.BackupDirectory);
                
                return ExportConfiguration(backupPath);
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("ConfigManager", $"Failed to backup configuration: {ex.Message}", ex);
                return false;
            }
        }
        
        /// <summary>
        /// Get configuration file path
        /// </summary>
        public string GetConfigFilePath()
        {
            return _configFilePath;
        }
        
        /// <summary>
        /// Check if configuration file exists
        /// </summary>
        public bool ConfigurationExists()
        {
            return File.Exists(_configFilePath);
        }
        
        /// <summary>
        /// Get configuration age
        /// </summary>
        public TimeSpan GetConfigurationAge()
        {
            lock (_lockObject)
            {
                return DateTime.Now - _configuration.LastModified;
            }
        }
    }
    
    /// <summary>
    /// Main configuration class for Atomic Linguistic System
    /// </summary>
    public class ALSConfiguration
    {
        // Processing settings
        public bool EnableQuantumProcessing { get; set; }
        public bool EnableRelativisticProcessing { get; set; }
        public bool EnableGoldenRatioOptimization { get; set; }
        public bool EnableSpellCorrection { get; set; }
        
        // Thresholds and limits
        public double QuantumThreshold { get; set; }
        public double CorrectionThreshold { get; set; }
        public double InteractionThreshold { get; set; }
        public int MaxQuantumStates { get; set; }
        public int MaxInteractionDistance { get; set; }
        public int MaxSuggestions { get; set; }
        public int MaxLogEntries { get; set; }
        
        // Golden ratio settings
        public double TargetGoldenRatio { get; set; }
        public double GoldenRatioTolerance { get; set; }
        public int MaxOptimizationIterations { get; set; }
        
        // Training settings
        public bool PreventDuplicates { get; set; }
        public bool AutoSave { get; set; }
        public bool IncrementalTraining { get; set; }
        public long MaxTrainingFileSize { get; set; }
        public TimeSpan AutoSaveInterval { get; set; }
        
        // Language settings
        public string DefaultLanguage { get; set; }
        public List<string> SupportedLanguages { get; set; }
        public bool EnableAutoLanguageDetection { get; set; }
        
        // File paths
        public string DataDirectory { get; set; }
        public string LogDirectory { get; set; }
        public string BackupDirectory { get; set; }
        public string TempDirectory { get; set; }
        
        // UI settings
        public string Theme { get; set; }
        public int FontSize { get; set; }
        public string FontFamily { get; set; }
        public bool EnableAnimations { get; set; }
        public int AutoRefreshInterval { get; set; }
        
        // Performance settings
        public int MaxConcurrentProcesses { get; set; }
        public int CacheSize { get; set; }
        public bool EnableCaching { get; set; }
        public long MemoryLimit { get; set; }
        
        // Logging settings
        public string LogLevel { get; set; }
        public bool EnableFileLogging { get; set; }
        public bool EnableConsoleLogging { get; set; }
        public int LogRetentionDays { get; set; }
        
        // Network settings
        public bool EnableWebScraping { get; set; }
        public int RequestTimeout { get; set; }
        public int MaxConcurrentRequests { get; set; }
        public string UserAgent { get; set; }
        
        // Security settings
        public bool EnableEncryption { get; set; }
        public string EncryptionKey { get; set; }
        public bool EnableBackup { get; set; }
        public int BackupInterval { get; set; }
        
        // Advanced settings
        public bool EnableExperimentalFeatures { get; set; }
        public bool DebugMode { get; set; }
        public bool ProfilingEnabled { get; set; }
        
        // Metadata
        public string Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
        public string ConfigurationId { get; set; }
        
        /// <summary>
        /// Clone configuration
        /// </summary>
        public ALSConfiguration Clone()
        {
            var json = System.Text.Json.JsonSerializer.Serialize(this);
            return System.Text.Json.JsonSerializer.Deserialize<ALSConfiguration>(json);
        }
    }
    
    /// <summary>
    /// Static ConfigManager instance for easy access
    /// </summary>
    public static class StaticConfigManager
    {
        private static ConfigManager _instance;
        
        public static ConfigManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ConfigManager();
                }
                return _instance;
            }
            set
            {
                _instance = value;
            }
        }
        
        public static void Initialize()
        {
            // Force creation of the instance
            if (_instance == null)
            {
                _instance = new ConfigManager();
            }
        }
        
        public static void LoadConfiguration(string configPath = null)
        {
            if (configPath != null)
            {
                _instance = new ConfigManager(configPath);
            }
            else
            {
                // Force creation with default path
                if (_instance == null)
                {
                    _instance = new ConfigManager();
                }
            }
        }
    }
    
    /// <summary>
    /// Event arguments for configuration changes
    /// </summary>
    public class ConfigurationChangedEventArgs : EventArgs
    {
        public ALSConfiguration OldConfiguration { get; }
        public ALSConfiguration NewConfiguration { get; }
        public DateTime ChangeTime { get; }
        
        public ConfigurationChangedEventArgs(ALSConfiguration oldConfig, ALSConfiguration newConfig)
        {
            OldConfiguration = oldConfig;
            NewConfiguration = newConfig;
            ChangeTime = DateTime.Now;
        }
    }
}