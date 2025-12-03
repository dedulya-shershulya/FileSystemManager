using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.FileSystems;

namespace FileSystemManager.Core.Contexts;

public class FileSystemContext
{
    public IFileSystem FileSystem { get; private set; }

    public FileSystemContext(IFileSystem fileSystem)
    {
        FileSystem = fileSystem;
    }

    public void Connect(IFileSystem system)
    {
        FileSystem = system;
    }

    public void Disconnect()
    {
        FileSystem = new NullFileSystem();
    }
}