namespace Meli.Products.API.Infrastructure.Exceptions;

/// <summary>
/// Excepción para errores de acceso a datos
/// </summary>
public class DataAccessException : Exception
{
    public string Operation { get; }

    public DataAccessException(string operation, string message)
        : base($"Data access error during {operation}: {message}")
    {
        Operation = operation;
    }

    public DataAccessException(string operation, string message, Exception innerException)
        : base($"Data access error during {operation}: {message}", innerException)
    {
        Operation = operation;
    }
}
