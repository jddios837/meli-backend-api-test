namespace Meli.Products.Data.Services;

/// <summary>
/// Contrato para operaciones de archivos
/// Abstrae las operaciones del sistema de archivos para facilitar testing y flexibilidad
/// </summary>
public interface IFileService
{
    /// <summary>
    /// Lee todo el contenido de un archivo como texto de forma asíncrona
    /// </summary>
    /// <param name="filePath">Ruta del archivo a leer</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Contenido del archivo como string</returns>
    /// <exception cref="FileNotFoundException">Si el archivo no existe</exception>
    /// <exception cref="UnauthorizedAccessException">Si no hay permisos para leer el archivo</exception>
    /// <exception cref="IOException">Si ocurre un error de E/S</exception>
    Task<string> ReadAllTextAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Escribe texto a un archivo de forma asíncrona, sobrescribiendo si existe
    /// </summary>
    /// <param name="filePath">Ruta del archivo a escribir</param>
    /// <param name="content">Contenido a escribir</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <exception cref="UnauthorizedAccessException">Si no hay permisos para escribir el archivo</exception>
    /// <exception cref="DirectoryNotFoundException">Si el directorio no existe</exception>
    /// <exception cref="IOException">Si ocurre un error de E/S</exception>
    Task WriteAllTextAsync(string filePath, string content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si un archivo existe
    /// </summary>
    /// <param name="filePath">Ruta del archivo a verificar</param>
    /// <returns>True si el archivo existe, false en caso contrario</returns>
    bool Exists(string filePath);

    /// <summary>
    /// Verifica si un directorio existe
    /// </summary>
    /// <param name="directoryPath">Ruta del directorio a verificar</param>
    /// <returns>True si el directorio existe, false en caso contrario</returns>
    bool DirectoryExists(string directoryPath);

    /// <summary>
    /// Crea un directorio y todos los directorios padre si no existen
    /// </summary>
    /// <param name="directoryPath">Ruta del directorio a crear</param>
    void CreateDirectory(string directoryPath);

    /// <summary>
    /// Obtiene información sobre un archivo
    /// </summary>
    /// <param name="filePath">Ruta del archivo</param>
    /// <returns>Información del archivo o null si no existe</returns>
    FileInfo? GetFileInfo(string filePath);

    /// <summary>
    /// Obtiene el tamaño de un archivo en bytes
    /// </summary>
    /// <param name="filePath">Ruta del archivo</param>
    /// <returns>Tamaño en bytes o -1 si el archivo no existe</returns>
    long GetFileSize(string filePath);

    /// <summary>
    /// Obtiene la fecha de última modificación de un archivo
    /// </summary>
    /// <param name="filePath">Ruta del archivo</param>
    /// <returns>Fecha de última modificación o null si el archivo no existe</returns>
    DateTime? GetLastWriteTime(string filePath);
}
