using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.FileSystems;
using FileSystemManager.Core.Types.Enums;
using FileSystemManager.Core.Types.Results;

namespace FileSystemManager.Commands;

public class ConnectCommand : ICommand
{
    private readonly string _address;
    private readonly ConnectionMode _mode;
    private readonly IFileSystemFactory _factory;

    public ConnectCommand(
        string address,
        ConnectionMode mode,
        IFileSystemFactory factory)
    {
        _address = address;
        _mode = mode;
        _factory = factory;
    }

    public ExecutionResult Execute(FileSystemContext context)
    {
        IFileSystem fs = _factory.Create(_address, _mode);
        if (fs is NullFileSystem)
        {
            return new ExecutionResult.Failure($"Failed to connect to '{_mode}' file system with path {_address}");
        }
        
        context.Connect(fs);
        return new ExecutionResult.Success("Successfully connected to " + _address + " with mode " + _mode);
    }
}