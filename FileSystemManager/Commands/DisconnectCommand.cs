using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class DisconnectCommand : ICommand
{
    public ExecutionResult Execute(FileSystemContext context)
    {
        context.Disconnect();
        return new ExecutionResult.Success("Successfully disconnected from file system");
    }
}