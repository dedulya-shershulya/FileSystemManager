using FileSystemManager.Core.Abstractions;
using FileSystemManager.Core.Types.Enums;

namespace FileSystemManager.Core.Writers;

public class WriterFactory : IWriterFactory
{
    public IWriter Create(WriterType type)
    {
        return type switch
        {
            WriterType.Console => new ConsoleWriter(),
            _ => new ConsoleWriter(),
        };
    }
}