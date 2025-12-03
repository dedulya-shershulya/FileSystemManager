using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Enums;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class FileShowCommand : ICommand
{
    private readonly string _path;
    private readonly WriterType _type;
    private readonly IWriterFactory _factory;

    public FileShowCommand(
        string path,
        WriterType type,
        IWriterFactory factory)
    {
        _path = path;
        _type = type;
        _factory = factory;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        if (!context.FileSystem.IsValidPathToFile(_path))
        {
            return new ExecutionResult.Failure("Invalid path to file");
        }
        
        context.FileSystem.ShowFile(
            _path,
            _factory.Create(_type));
        return new ExecutionResult.Success("");
    }
}