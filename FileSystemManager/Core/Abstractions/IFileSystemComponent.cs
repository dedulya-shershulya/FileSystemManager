using FileSystemManager.Core.Visitors;

namespace FileSystemManager.Core.Abstractions;

public interface IFileSystemComponent
{
    string Name { get; }

    void Accept(IFileSystemVisitor visitor);
}