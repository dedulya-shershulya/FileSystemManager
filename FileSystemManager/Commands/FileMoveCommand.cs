using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class FileMoveCommand : ICommand
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileMoveCommand(string sourcePath, string destinationPath)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        if (!context.FileSystem.IsValidPathToFile(_sourcePath) ||
            !context.FileSystem.IsValidPathToDirectory(_destinationPath))
        {
            return new ExecutionResult.Failure("Invalid path");
        }
        
        context.FileSystem.MoveFile(_sourcePath, _destinationPath);
        return new ExecutionResult.Success("Successfully moved to " + _destinationPath);
    }
}