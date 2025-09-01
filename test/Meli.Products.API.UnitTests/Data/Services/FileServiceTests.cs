using FluentAssertions;
using Meli.Products.Data.Services;

namespace Meli.Products.API.UnitTests.Data.Services;

/// <summary>
/// Tests unitarios para FileService
/// Verifica operaciones de archivo con manejo de excepciones
/// </summary>
public class FileServiceTests : IDisposable
{
    private readonly FileService _fileService;
    private readonly string _tempDirectory;
    private readonly string _testFilePath;
    private readonly string _nonExistentFilePath;

    public FileServiceTests()
    {
        _fileService = new FileService();
        _tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        _testFilePath = Path.Combine(_tempDirectory, "test.txt");
        _nonExistentFilePath = Path.Combine(_tempDirectory, "nonexistent.txt");
        
        Directory.CreateDirectory(_tempDirectory);
    }

    #region ReadAllTextAsync Tests

    [Fact]
    public async Task ReadAllTextAsync_WithExistingFile_ShouldReturnContent()
    {
        // Arrange
        var expectedContent = "Test content with UTF-8 characters: áéíóú ñ 中文";
        await File.WriteAllTextAsync(_testFilePath, expectedContent, System.Text.Encoding.UTF8);

        // Act
        var result = await _fileService.ReadAllTextAsync(_testFilePath);

        // Assert
        result.Should().Be(expectedContent);
    }

    [Fact]
    public async Task ReadAllTextAsync_WithNonExistentFile_ShouldThrowFileNotFoundException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.ReadAllTextAsync(_nonExistentFilePath))
            .Should().ThrowAsync<FileNotFoundException>()
            .WithMessage($"El archivo '{_nonExistentFilePath}' no fue encontrado.");
    }

    [Fact]
    public async Task ReadAllTextAsync_WithNullFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.ReadAllTextAsync(null!))
            .Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ReadAllTextAsync_WithEmptyFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.ReadAllTextAsync(""))
            .Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ReadAllTextAsync_WithWhitespaceFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.ReadAllTextAsync("   "))
            .Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ReadAllTextAsync_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        var content = "Test content";
        await File.WriteAllTextAsync(_testFilePath, content);
        
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await FluentActions.Invoking(() => _fileService.ReadAllTextAsync(_testFilePath, cts.Token))
            .Should().ThrowAsync<IOException>();
    }

    #endregion

    #region WriteAllTextAsync Tests

    [Fact]
    public async Task WriteAllTextAsync_WithValidContent_ShouldWriteFile()
    {
        // Arrange
        var content = "Test content with UTF-8 characters: áéíóú ñ 中文";

        // Act
        await _fileService.WriteAllTextAsync(_testFilePath, content);

        // Assert
        File.Exists(_testFilePath).Should().BeTrue();
        var writtenContent = await File.ReadAllTextAsync(_testFilePath, System.Text.Encoding.UTF8);
        writtenContent.Should().Be(content);
    }

    [Fact]
    public async Task WriteAllTextAsync_WithNonExistentDirectory_ShouldCreateDirectory()
    {
        // Arrange
        var nestedPath = Path.Combine(_tempDirectory, "nested", "directory", "file.txt");
        var content = "Test content";

        // Act
        await _fileService.WriteAllTextAsync(nestedPath, content);

        // Assert
        File.Exists(nestedPath).Should().BeTrue();
        var writtenContent = await File.ReadAllTextAsync(nestedPath);
        writtenContent.Should().Be(content);
    }

    [Fact]
    public async Task WriteAllTextAsync_WithNullFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.WriteAllTextAsync(null!, "content"))
            .Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task WriteAllTextAsync_WithEmptyFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.WriteAllTextAsync("", "content"))
            .Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task WriteAllTextAsync_WithNullContent_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _fileService.WriteAllTextAsync(_testFilePath, null!))
            .Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task WriteAllTextAsync_WithEmptyContent_ShouldWriteEmptyFile()
    {
        // Arrange
        var content = "";

        // Act
        await _fileService.WriteAllTextAsync(_testFilePath, content);

        // Assert
        File.Exists(_testFilePath).Should().BeTrue();
        var writtenContent = await File.ReadAllTextAsync(_testFilePath);
        writtenContent.Should().Be(content);
    }

    [Fact]
    public async Task WriteAllTextAsync_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await FluentActions.Invoking(() => _fileService.WriteAllTextAsync(_testFilePath, "content", cts.Token))
            .Should().ThrowAsync<IOException>();
    }

    #endregion

    #region Exists Tests

    [Fact]
    public void Exists_WithExistingFile_ShouldReturnTrue()
    {
        // Arrange
        File.WriteAllText(_testFilePath, "test content");

        // Act
        var result = _fileService.Exists(_testFilePath);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Exists_WithNonExistentFile_ShouldReturnFalse()
    {
        // Act
        var result = _fileService.Exists(_nonExistentFilePath);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Exists_WithNullFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.Exists(null!))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Exists_WithEmptyFilePath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.Exists(""))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Exists_WithInvalidPath_ShouldReturnFalse()
    {
        // Arrange
        var invalidPath = "invalid:path<>|";

        // Act
        var result = _fileService.Exists(invalidPath);

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region DirectoryExists Tests

    [Fact]
    public void DirectoryExists_WithExistingDirectory_ShouldReturnTrue()
    {
        // Act
        var result = _fileService.DirectoryExists(_tempDirectory);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void DirectoryExists_WithNonExistentDirectory_ShouldReturnFalse()
    {
        // Arrange
        var nonExistentDir = Path.Combine(_tempDirectory, "nonexistent");

        // Act
        var result = _fileService.DirectoryExists(nonExistentDir);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void DirectoryExists_WithNullPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.DirectoryExists(null!))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void DirectoryExists_WithEmptyPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.DirectoryExists(""))
            .Should().Throw<ArgumentException>();
    }

    #endregion

    #region CreateDirectory Tests

    [Fact]
    public void CreateDirectory_WithNonExistentDirectory_ShouldCreateDirectory()
    {
        // Arrange
        var newDirPath = Path.Combine(_tempDirectory, "newdir");

        // Act
        _fileService.CreateDirectory(newDirPath);

        // Assert
        Directory.Exists(newDirPath).Should().BeTrue();
    }

    [Fact]
    public void CreateDirectory_WithExistingDirectory_ShouldNotThrow()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.CreateDirectory(_tempDirectory))
            .Should().NotThrow();
    }

    [Fact]
    public void CreateDirectory_WithNestedPath_ShouldCreateAllDirectories()
    {
        // Arrange
        var nestedPath = Path.Combine(_tempDirectory, "level1", "level2", "level3");

        // Act
        _fileService.CreateDirectory(nestedPath);

        // Assert
        Directory.Exists(nestedPath).Should().BeTrue();
    }

    [Fact]
    public void CreateDirectory_WithNullPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.CreateDirectory(null!))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreateDirectory_WithEmptyPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.CreateDirectory(""))
            .Should().Throw<ArgumentException>();
    }

    #endregion

    #region GetFileInfo Tests

    [Fact]
    public void GetFileInfo_WithExistingFile_ShouldReturnFileInfo()
    {
        // Arrange
        var content = "test content";
        File.WriteAllText(_testFilePath, content);

        // Act
        var result = _fileService.GetFileInfo(_testFilePath);

        // Assert
        result.Should().NotBeNull();
        result!.Exists.Should().BeTrue();
        result.Name.Should().Be(Path.GetFileName(_testFilePath));
        result.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public void GetFileInfo_WithNonExistentFile_ShouldReturnNull()
    {
        // Act
        var result = _fileService.GetFileInfo(_nonExistentFilePath);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetFileInfo_WithNullPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.GetFileInfo(null!))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void GetFileInfo_WithInvalidPath_ShouldReturnNull()
    {
        // Arrange
        var invalidPath = "invalid:path<>|";

        // Act
        var result = _fileService.GetFileInfo(invalidPath);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetFileSize Tests

    [Fact]
    public async Task GetFileSize_WithExistingFile_ShouldReturnCorrectSize()
    {
        // Arrange
        var content = "test content with specific length";
        // Use the same method as FileService to write
        await _fileService.WriteAllTextAsync(_testFilePath, content);

        // Act
        var result = _fileService.GetFileSize(_testFilePath);
        
        // Assert - verificamos que el tamaño sea mayor que 0 y razonable
        result.Should().BeGreaterThan(0);
        result.Should().BeLessOrEqualTo(content.Length * 4); // UTF-8 can be up to 4 bytes per char
    }

    [Fact]
    public void GetFileSize_WithNonExistentFile_ShouldReturnMinusOne()
    {
        // Act
        var result = _fileService.GetFileSize(_nonExistentFilePath);

        // Assert
        result.Should().Be(-1);
    }

    [Fact]
    public void GetFileSize_WithNullPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.GetFileSize(null!))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void GetFileSize_WithEmptyFile_ShouldReturnZero()
    {
        // Arrange
        File.WriteAllText(_testFilePath, "");

        // Act
        var result = _fileService.GetFileSize(_testFilePath);

        // Assert
        result.Should().Be(0);
    }

    #endregion

    #region GetLastWriteTime Tests

    [Fact]
    public void GetLastWriteTime_WithExistingFile_ShouldReturnWriteTime()
    {
        // Arrange
        File.WriteAllText(_testFilePath, "test content");
        var beforeWrite = DateTime.Now.AddSeconds(-1);
        var afterWrite = DateTime.Now.AddSeconds(1);

        // Act
        var result = _fileService.GetLastWriteTime(_testFilePath);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeAfter(beforeWrite);
        result.Should().BeBefore(afterWrite);
    }

    [Fact]
    public void GetLastWriteTime_WithNonExistentFile_ShouldReturnNull()
    {
        // Act
        var result = _fileService.GetLastWriteTime(_nonExistentFilePath);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetLastWriteTime_WithNullPath_ShouldThrowArgumentException()
    {
        // Act & Assert
        FluentActions.Invoking(() => _fileService.GetLastWriteTime(null!))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void GetLastWriteTime_WithInvalidPath_ShouldReturnNull()
    {
        // Arrange
        var invalidPath = "invalid:path<>|";

        // Act
        var result = _fileService.GetLastWriteTime(invalidPath);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region UTF-8 Encoding Tests

    [Fact]
    public async Task ReadWriteAsync_WithUTF8Characters_ShouldPreserveEncoding()
    {
        // Arrange
        var content = "Test with special characters: áéíóú ñ ç 中文 🚀 emoji";

        // Act
        await _fileService.WriteAllTextAsync(_testFilePath, content);
        var result = await _fileService.ReadAllTextAsync(_testFilePath);

        // Assert
        result.Should().Be(content);
    }

    [Fact]
    public async Task ReadWriteAsync_WithMultilineContent_ShouldPreserveLineBreaks()
    {
        // Arrange
        var content = "Line 1\nLine 2\r\nLine 3\nLine 4";

        // Act
        await _fileService.WriteAllTextAsync(_testFilePath, content);
        var result = await _fileService.ReadAllTextAsync(_testFilePath);

        // Assert
        result.Should().Be(content);
    }

    #endregion

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
        {
            try
            {
                Directory.Delete(_tempDirectory, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}
