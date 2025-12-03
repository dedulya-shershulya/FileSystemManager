using FileSystemManager.Core.Types.Enums;

namespace FileSystemManager.Core.Abstractions;

public interface IWriterFactory
{
    IWriter Create(WriterType type);
}