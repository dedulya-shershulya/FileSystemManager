using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class FileRenameCommand : ICommand
{
    private readonly string _path;
    private readonly string _name;

    public FileRenameCommand(string path, string name)
    {
        _path = path;
        _name = name;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        if (!context.FileSystem.IsValidPathToFile(_path))
        {
            return new ExecutionResult.Failure("Invalid path to file");
        }
        
        context.FileSystem.RenameFile(_path, _name);
        return new ExecutionResult.Success("Successfully renamed to " + _name);
    }
}