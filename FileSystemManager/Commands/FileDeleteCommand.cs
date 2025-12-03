using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class FileDeleteCommand : ICommand
{
    private readonly string _path;

    public FileDeleteCommand(string path)
    {
        _path = path;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        if (!context.FileSystem.IsValidPathToFile(_path))
        {
            return new ExecutionResult.Failure("Invalid path to file");
        }
        
        context.FileSystem.DeleteFile(_path);
        return new ExecutionResult.Success("Successfully deleted file" + _path);
    }
}