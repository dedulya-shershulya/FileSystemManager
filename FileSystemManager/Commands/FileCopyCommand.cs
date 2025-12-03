using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class FileCopyCommand : ICommand
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileCopyCommand(string sourcePath, string destinationPath)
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
        
        context.FileSystem.CopyFile(_sourcePath, _destinationPath);
        return new ExecutionResult.Success("Successfully copied to " + _destinationPath);
    }
}