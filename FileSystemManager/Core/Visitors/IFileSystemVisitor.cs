using FileSystemManager.Core.FileSystemComponents;

namespace FileSystemManager.Core.Visitors;

public interface IFileSystemVisitor
{ 
    void Visit(DirectoryComponent component);

    void Visit(FileComponent component);
}