using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;
using FileSystemManager.Core.Visitors;

namespace FileSystemManager.Commands;

public class TreeListCommand : ICommand
{
    private readonly IFileSystemVisitor _fileSystemVisitor;

    public TreeListCommand(IFileSystemVisitor fileSystemVisitor)
    {
        _fileSystemVisitor = fileSystemVisitor;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        context.FileSystem.GetRootComponent().Accept(_fileSystemVisitor);
        return new ExecutionResult.Success("");
    }
}