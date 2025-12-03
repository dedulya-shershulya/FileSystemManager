using FileSystemManager.Core.Types.Enums;

namespace FileSystemManager.Core.Abstractions;

public interface IFileSystemFactory
{
    IFileSystem Create(string absolutePath, ConnectionMode mode);
}