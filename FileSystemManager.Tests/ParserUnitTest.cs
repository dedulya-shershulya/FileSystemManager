using FileSystemManager.Commands;
using FileSystemManager.Core.FileSystems;
using FileSystemManager.Core.Types.Enums;
using FileSystemManager.Core.Visitors;
using FileSystemManager.Core.Writers;
using FileSystemManager.Parsing;

namespace FileSystemManager.Tests;

public class ParserUnitTests
{
    private readonly ConsoleParser _parser;
    private readonly string _relativePath;
    private readonly string _absolutePath;

    public ParserUnitTests()
    {
        _parser = new ConsoleParser(new ParserChainFactory().Create());
        _relativePath = "sample_folder";
        _absolutePath = Path.GetFullPath(_relativePath);
    }

    [Fact]
    public void Parser_ShouldReturnConnectCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"connect {_relativePath} -m local";
        var expectedResult = new ConnectCommand(_absolutePath, ConnectionMode.Local, new FileSystemFactory());

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnTreeGoToCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"tree goto {_absolutePath}";
        var expectedResult = new TreeGoToCommand($"{_absolutePath}");

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnTreeListCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = "tree list -d 3";
        var expectedResult = new TreeListCommand(new ConsoleFileSystemVisitor(
            3,
            "|->",
            "|->",
            "  "));

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnFileMoveCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"file move {_relativePath}\\file.txt {_relativePath}\\inner_folder";
        var expectedResult = new FileMoveCommand(
            $"{_relativePath}\\file.txt",
            $"{_relativePath}\\inner_folder");

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnFileCopyCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"file copy {_relativePath}\\file.txt {_relativePath}\\inner_folder";
        var expectedResult = new FileCopyCommand(
            $"{_relativePath}\\file.txt",
            $"{_relativePath}\\inner_folder");

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnFileShowCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"file show {_relativePath}\\file.txt -m console";
        var expectedResult = new FileShowCommand(
            $"{_relativePath}\\file.txt",
            WriterType.Console,
            new WriterFactory());

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnFileRenameCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"file rename {_relativePath}\\file.txt bazar_vokzal.txt";
        var expectedResult = new FileRenameCommand($"{_relativePath}\\file.txt", "bazar_vokzal.txt");

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnFileDeleteCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = $"file delete {_relativePath}\\file.txt";
        var expectedResult = new FileDeleteCommand($"{_relativePath}\\file.txt");

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }

    [Fact]
    public void Parser_ShouldReturnDisconnectCommand_WhenParsingConsole()
    {
        // Arrange
        string consoleCommand = "disconnect";
        var expectedResult = new DisconnectCommand();

        // Act
        ICommand? result = _parser.Parse(consoleCommand.Split(' ',  StringSplitOptions.RemoveEmptyEntries));

        // Assert
        Assert.Equivalent(expectedResult, result);
    }
}