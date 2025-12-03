using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.FileSystemComponents;

namespace FileSystemManager.Core.FileSystems;

public class LocalFileSystem : IFileSystem
{
    private string _path;

    public LocalFileSystem(string basePath)
    {
        _path = Path.GetFullPath(basePath);
    }

    public void SystemGoTo(string pathToDirectory)
    {
        string newPath = GetResolvedPath(pathToDirectory);
        
        if (!Directory.Exists(newPath))
            throw new DirectoryNotFoundException($"Directory not found: {newPath}");

        _path = newPath;
    }

    public void MoveFile(string sourcePath, string destinationPath)
    {
        string fullSource = GetResolvedPath(sourcePath);
        string fullDest = GetResolvedPath(destinationPath);
        
        string fileName = Path.GetFileName(fullSource);
        string newFilePath = Path.Combine(fullDest, fileName);
        
        newFilePath = GetUniqueFilePath(newFilePath);
        
        if (Path.GetFullPath(fullSource).Equals(Path.GetFullPath(newFilePath), StringComparison.OrdinalIgnoreCase))
            return;
        
        File.Move(fullSource, newFilePath);
    }

    public void CopyFile(string sourcePath, string destinationPath)
    {
        string fullSource = GetResolvedPath(sourcePath);
        string fullDest = GetResolvedPath(destinationPath);
        
        string fileName = Path.GetFileName(fullSource);
        string newFilePath = Path.Combine(fullDest, fileName);
        
        newFilePath = GetUniqueFilePath(newFilePath);
        
        File.Copy(fullSource, newFilePath);
    }

    public void DeleteFile(string pathToFile)
    {
        string fullPath = GetResolvedPath(pathToFile);
        File.Delete(fullPath);
    }

    public void RenameFile(string pathToFile, string newName)
    {
        string fullPath = GetResolvedPath(pathToFile);
        string directory = Path.GetDirectoryName(fullPath) ?? _path;
        string newPath = Path.Combine(directory, newName);
        
        File.Move(fullPath, newPath);
    }

    public void ShowFile(string pathToFile, IWriter writer)
    {
        string fullPath = GetResolvedPath(pathToFile);
        writer.Write($"--= {Path.GetFileName(fullPath)} =--");
        
        foreach (var line in File.ReadLines(fullPath))
        {
            writer.Write(line);
        }
    }

    public IFileSystemComponent GetRootComponent()
    {
        var factory = new FileSystemComponentFactory();
        return factory.Create(_path);
    }

    public bool IsValidPathToFile(string path)
    {
        string fullPath = GetResolvedPath(path);
        return File.Exists(fullPath);
    }

    public bool IsValidPathToDirectory(string path)
    {
        string fullPath = GetResolvedPath(path);
        return Directory.Exists(fullPath);
    }

    private string GetResolvedPath(string path)
    {
        if (Path.IsPathRooted(path))
        {
            return Path.GetFullPath(path);
        }
        
        string combined = Path.Combine(_path, path);
        return Path.GetFullPath(combined);
    }
    
    private string GetUniqueFilePath(string filePath)
    {
        if (!File.Exists(filePath))
            return filePath;

        string directory = Path.GetDirectoryName(filePath) ?? _path;
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
        string extension = Path.GetExtension(filePath);
        
        int counter = 1;
        string newFilePath;
        
        do
        {
            newFilePath = Path.Combine(directory, $"{fileNameWithoutExtension}({counter}){extension}");
            counter++;
        } while (File.Exists(newFilePath));
        
        return newFilePath;
    }
}