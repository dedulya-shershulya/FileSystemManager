using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class TreeGoToCommand : ICommand
{
    private readonly string _path;

    public TreeGoToCommand(string path)
    {
        _path = path;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        if (!context.FileSystem.IsValidPathToDirectory(_path))
        {
            return new ExecutionResult.Failure("Invalid path to directory");
        }
        
        context.FileSystem.SystemGoTo(_path);
        return new ExecutionResult.Success("Successfully got " + _path);
    }
}