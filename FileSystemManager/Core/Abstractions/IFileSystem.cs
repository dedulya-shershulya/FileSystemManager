namespace FileSystemManager.Core.Abstractions;

public interface IFileSystem
{
    void SystemGoTo(string pathToDirectory);

    IFileSystemComponent GetRootComponent();

    void ShowFile(
        string pathToFile,
        IWriter writer);

    void MoveFile(
        string pathToFile,
        string pathToDirectory);

    void CopyFile(
        string pathToFile,
        string pathToDirectory);

    void DeleteFile(string pathToFile);

    void RenameFile(
        string pathToFile, 
        string newName);

    bool IsValidPathToFile(string path);
    
    bool IsValidPathToDirectory(string path);
}