using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.Types.Enums;

namespace FileSystemManager.Core.FileSystems;

public class FileSystemFactory : IFileSystemFactory
{
    public IFileSystem Create(string absolutePath, ConnectionMode mode)
    {
        return mode switch
        {
            ConnectionMode.Local => CreateLocalFileSystem(absolutePath),
            _ => new NullFileSystem(),
        };
    }
    
    private IFileSystem CreateLocalFileSystem(string absolutePath)
    {
        if (string.IsNullOrWhiteSpace(absolutePath))
            return new NullFileSystem();
        
        var fullPath = Path.GetFullPath(absolutePath);
        
        return !Directory.Exists(fullPath)
            ? new NullFileSystem()
            : new LocalFileSystem(absolutePath);
    }
}