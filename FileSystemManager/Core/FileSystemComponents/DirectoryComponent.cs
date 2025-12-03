using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.Visitors;

namespace FileSystemManager.Core.FileSystemComponents;

public class DirectoryComponent : IFileSystemComponent
{
    public DirectoryComponent(
        string name,
        IReadOnlyCollection<IFileSystemComponent> children)
    {
        Name = name;
        Children = children;
    }

    public string Name { get; }
    public IReadOnlyCollection<IFileSystemComponent> Children { get; }
    
    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }
}