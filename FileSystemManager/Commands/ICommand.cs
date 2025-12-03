using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public interface ICommand
{
    ExecutionResult Execute(FileSystemContext context);
}