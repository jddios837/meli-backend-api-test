namespace Meli.Products.Data.Configuration;

/// <summary>
/// Opciones de configuración para el almacenamiento en archivos JSON
/// Se vincula con la sección "FileStorage" del appsettings.json
/// </summary>
public class FileStorageOptions
{
    /// <summary>
    /// Nombre de la sección de configuración
    /// </summary>
    public const string SectionName = "FileStorage";

    /// <summary>
    /// Ruta base donde se almacenan los archivos de datos
    /// </summary>
    public string BasePath { get; set; } = "Data";

    /// <summary>
    /// Nombre del archivo que contiene los productos
    /// </summary>
    public string ProductsFileName { get; set; } = "products.json";

    /// <summary>
    /// Nombre del archivo que contiene los vendedores
    /// </summary>
    public string SellersFileName { get; set; } = "sellers.json";

    /// <summary>
    /// Tiempo de expiración del cache en minutos
    /// </summary>
    public int CacheExpirationMinutes { get; set; } = 30;

    /// <summary>
    /// Tiempo de expiración del cache de búsquedas en minutos
    /// </summary>
    public int SearchCacheExpirationMinutes { get; set; } = 15;

    /// <summary>
    /// Tiempo de expiración del cache de metadatos en minutos
    /// </summary>
    public int MetadataCacheExpirationMinutes { get; set; } = 60;

    /// <summary>
    /// Indica si se debe crear automáticamente datos de ejemplo si no existen archivos
    /// </summary>
    public bool CreateSampleDataIfEmpty { get; set; } = true;

    /// <summary>
    /// Indica si se debe validar la integridad de los datos al cargar
    /// </summary>
    public bool ValidateDataIntegrity { get; set; } = true;

    /// <summary>
    /// Tamaño máximo del archivo en MB (0 = sin límite)
    /// </summary>
    public int MaxFileSizeMB { get; set; } = 50;

    /// <summary>
    /// Indica si se deben crear copias de respaldo antes de escribir
    /// </summary>
    public bool CreateBackups { get; set; } = true;

    /// <summary>
    /// Número máximo de archivos de respaldo a mantener
    /// </summary>
    public int MaxBackupFiles { get; set; } = 5;

    /// <summary>
    /// Prefijo para archivos de respaldo
    /// </summary>
    public string BackupPrefix { get; set; } = "backup_";

    /// <summary>
    /// Extensión para archivos de respaldo
    /// </summary>
    public string BackupExtension { get; set; } = ".bak";

    /// <summary>
    /// Ruta completa al archivo de productos
    /// </summary>
    public string ProductsFilePath => Path.Combine(BasePath, ProductsFileName);

    /// <summary>
    /// Ruta completa al archivo de vendedores
    /// </summary>
    public string SellersFilePath => Path.Combine(BasePath, SellersFileName);

    /// <summary>
    /// Obtiene la ruta completa de un archivo de respaldo
    /// </summary>
    public string GetBackupFilePath(string originalFileName, DateTime timestamp)
    {
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
        var extension = Path.GetExtension(originalFileName);
        var backupFileName = $"{BackupPrefix}{nameWithoutExtension}_{timestamp:yyyyMMdd_HHmmss}{extension}{BackupExtension}";
        return Path.Combine(BasePath, "Backups", backupFileName);
    }

    /// <summary>
    /// Valida la configuración
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(BasePath))
            throw new ArgumentException("BasePath no puede estar vacío", nameof(BasePath));

        if (string.IsNullOrWhiteSpace(ProductsFileName))
            throw new ArgumentException("ProductsFileName no puede estar vacío", nameof(ProductsFileName));

        if (string.IsNullOrWhiteSpace(SellersFileName))
            throw new ArgumentException("SellersFileName no puede estar vacío", nameof(SellersFileName));

        if (CacheExpirationMinutes <= 0)
            throw new ArgumentException("CacheExpirationMinutes debe ser mayor a cero", nameof(CacheExpirationMinutes));

        if (SearchCacheExpirationMinutes <= 0)
            throw new ArgumentException("SearchCacheExpirationMinutes debe ser mayor a cero", nameof(SearchCacheExpirationMinutes));

        if (MetadataCacheExpirationMinutes <= 0)
            throw new ArgumentException("MetadataCacheExpirationMinutes debe ser mayor a cero", nameof(MetadataCacheExpirationMinutes));

        if (MaxFileSizeMB < 0)
            throw new ArgumentException("MaxFileSizeMB no puede ser negativo", nameof(MaxFileSizeMB));

        if (MaxBackupFiles < 0)
            throw new ArgumentException("MaxBackupFiles no puede ser negativo", nameof(MaxBackupFiles));
    }

    /// <summary>
    /// Crea las rutas de directorios si no existen
    /// </summary>
    public void EnsureDirectoriesExist()
    {
        if (!Directory.Exists(BasePath))
        {
            Directory.CreateDirectory(BasePath);
        }

        if (CreateBackups)
        {
            var backupPath = Path.Combine(BasePath, "Backups");
            if (!Directory.Exists(backupPath))
            {
                Directory.CreateDirectory(backupPath);
            }
        }
    }

    /// <summary>
    /// Obtiene información sobre el estado del almacenamiento
    /// </summary>
    public FileStorageStatus GetStatus()
    {
        return new FileStorageStatus
        {
            BasePathExists = Directory.Exists(BasePath),
            ProductsFileExists = File.Exists(ProductsFilePath),
            SellersFileExists = File.Exists(SellersFilePath),
            ProductsFileSize = File.Exists(ProductsFilePath) ? new FileInfo(ProductsFilePath).Length : 0,
            SellersFileSize = File.Exists(SellersFilePath) ? new FileInfo(SellersFilePath).Length : 0,
            ProductsLastModified = File.Exists(ProductsFilePath) ? new FileInfo(ProductsFilePath).LastWriteTime : null,
            SellersLastModified = File.Exists(SellersFilePath) ? new FileInfo(SellersFilePath).LastWriteTime : null
        };
    }
}

/// <summary>
/// Información sobre el estado del sistema de almacenamiento
/// </summary>
public class FileStorageStatus
{
    public bool BasePathExists { get; set; }
    public bool ProductsFileExists { get; set; }
    public bool SellersFileExists { get; set; }
    public long ProductsFileSize { get; set; }
    public long SellersFileSize { get; set; }
    public DateTime? ProductsLastModified { get; set; }
    public DateTime? SellersLastModified { get; set; }

    public bool IsHealthy => BasePathExists && ProductsFileExists && SellersFileExists;
    public long TotalSizeBytes => ProductsFileSize + SellersFileSize;
    public string TotalSizeFormatted => FormatFileSize(TotalSizeBytes);

    private static string FormatFileSize(long bytes)
    {
        const int scale = 1024;
        string[] orders = new string[] { "GB", "MB", "KB", "Bytes" };
        long max = (long)Math.Pow(scale, orders.Length - 1);

        foreach (string order in orders)
        {
            if (bytes > max)
                return string.Format("{0:##.##} {1}", decimal.Divide(bytes, max), order);

            max /= scale;
        }
        return "0 Bytes";
    }
}
