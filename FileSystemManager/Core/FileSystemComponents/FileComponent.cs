using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.Visitors;

namespace FileSystemManager.Core.FileSystemComponents;

public class FileComponent : IFileSystemComponent
{
    public FileComponent(string name)
    {
        Name = name;
    }

    public string Name { get; }
    
    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }
}