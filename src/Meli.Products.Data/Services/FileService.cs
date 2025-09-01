using System.Text;

namespace Meli.Products.Data.Services;

/// <summary>
/// Implementación concreta del servicio de archivos
/// Provee operaciones thread-safe para manejo de archivos con encoding UTF-8
/// </summary>
public class FileService : IFileService
{
    private static readonly Encoding DefaultEncoding = Encoding.UTF8;

    /// <inheritdoc />
    public async Task<string> ReadAllTextAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        try
        {
            return await File.ReadAllTextAsync(filePath, DefaultEncoding, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (FileNotFoundException)
        {
            throw new FileNotFoundException($"El archivo '{filePath}' no fue encontrado.", filePath);
        }
        catch (UnauthorizedAccessException)
        {
            throw new UnauthorizedAccessException($"No hay permisos para leer el archivo '{filePath}'.");
        }
        catch (DirectoryNotFoundException)
        {
            throw new DirectoryNotFoundException($"El directorio del archivo '{filePath}' no existe.");
        }
        catch (IOException ex)
        {
            throw new IOException($"Error de E/S al leer el archivo '{filePath}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new IOException($"Error inesperado al leer el archivo '{filePath}': {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public async Task WriteAllTextAsync(string filePath, string content, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(content);

        try
        {
            // Crear directorio si no existe
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(filePath, content, DefaultEncoding, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (UnauthorizedAccessException)
        {
            throw new UnauthorizedAccessException($"No hay permisos para escribir el archivo '{filePath}'.");
        }
        catch (DirectoryNotFoundException)
        {
            throw new DirectoryNotFoundException($"El directorio del archivo '{filePath}' no existe y no se pudo crear.");
        }
        catch (IOException ex)
        {
            throw new IOException($"Error de E/S al escribir el archivo '{filePath}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new IOException($"Error inesperado al escribir el archivo '{filePath}': {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public bool Exists(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        try
        {
            return File.Exists(filePath);
        }
        catch
        {
            // Si hay cualquier error (permisos, ruta inválida, etc.), asumimos que no existe
            return false;
        }
    }

    /// <inheritdoc />
    public bool DirectoryExists(string directoryPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

        try
        {
            return Directory.Exists(directoryPath);
        }
        catch
        {
            // Si hay cualquier error (permisos, ruta inválida, etc.), asumimos que no existe
            return false;
        }
    }

    /// <inheritdoc />
    public void CreateDirectory(string directoryPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

        try
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
        catch (UnauthorizedAccessException)
        {
            throw new UnauthorizedAccessException($"No hay permisos para crear el directorio '{directoryPath}'.");
        }
        catch (IOException ex)
        {
            throw new IOException($"Error de E/S al crear el directorio '{directoryPath}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new IOException($"Error inesperado al crear el directorio '{directoryPath}': {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public FileInfo? GetFileInfo(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        try
        {
            var fileInfo = new FileInfo(filePath);
            return fileInfo.Exists ? fileInfo : null;
        }
        catch
        {
            // Si hay cualquier error, retornamos null
            return null;
        }
    }

    /// <inheritdoc />
    public long GetFileSize(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        try
        {
            var fileInfo = new FileInfo(filePath);
            return fileInfo.Exists ? fileInfo.Length : -1;
        }
        catch
        {
            // Si hay cualquier error, retornamos -1
            return -1;
        }
    }

    /// <inheritdoc />
    public DateTime? GetLastWriteTime(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        try
        {
            var fileInfo = new FileInfo(filePath);
            return fileInfo.Exists ? fileInfo.LastWriteTime : null;
        }
        catch
        {
            // Si hay cualquier error, retornamos null
            return null;
        }
    }
}
