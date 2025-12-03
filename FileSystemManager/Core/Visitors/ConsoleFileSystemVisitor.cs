using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.FileSystemComponents;

namespace FileSystemManager.Core.Visitors;

public class ConsoleFileSystemVisitor : IFileSystemVisitor
{
    private readonly int _depth;
    private int _currentDepth;
    private readonly string _fileSymbol;
    private readonly string _directorySymbol;
    private readonly string _spaceSymbol;

    public ConsoleFileSystemVisitor(
        int depth,
        string fileSymbol,
        string directorySymbol,
        string spaceSymbol)
    {
        _depth = depth;
        _currentDepth = 0;
        _fileSymbol = fileSymbol;
        _directorySymbol = directorySymbol;
        _spaceSymbol = spaceSymbol;
    }

    public void Visit(DirectoryComponent component)
    {
        WriteIndented(component);
        ++_currentDepth;
        if (_currentDepth > 0 && _currentDepth <= _depth)
        {
            foreach (IFileSystemComponent innerComponent in component.Children)
            {
                innerComponent.Accept(this);
            }
        }

        --_currentDepth;
    }

    public void Visit(FileComponent component)
    {
        WriteIndented(component);
    }

    private void WriteIndented(FileComponent component)
    {
        if (_currentDepth > 0)
        {
            Console.Write(string.Concat(Enumerable.Repeat(_spaceSymbol, _currentDepth)));
            Console.Write(_fileSymbol);
        }

        Console.WriteLine(component.Name);
    }

    private void WriteIndented(DirectoryComponent component)
    {
        if (_currentDepth > 0)
        {
            Console.Write(string.Concat(Enumerable.Repeat(_spaceSymbol, _currentDepth)));
            Console.Write(_directorySymbol);
        }

        Console.WriteLine(component.Name);
    }
}