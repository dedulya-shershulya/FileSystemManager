using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.FileSystemComponents;

namespace FileSystemManager.Core.FileSystems;

public class NullFileSystem : IFileSystem
{
    public void SystemGoTo(string pathToDirectory)
    {
    }

    public IFileSystemComponent GetRootComponent()
    {
        return new DirectoryComponent(string.Empty, []);
    }

    public void ShowFile(string pathToFile, IWriter writer)
    {
    }

    public void MoveFile(string pathToFile, string pathToDirectory)
    {
    }

    public void CopyFile(string pathToFile, string pathToDirectory)
    {
    }

    public void DeleteFile(string pathToFile)
    {
    }

    public void RenameFile(string pathToFile, string newName)
    {
    }

    public bool IsValidPathToFile(string path)
    {
        return true;
    }

    public bool IsValidPathToDirectory(string path)
    {
        return true;
    }
}