using FileSystemManager.Core.Types.Enums;
using SourceKit.Generators.Builder.Annotations;

namespace FileSystemManager.Commands.Models;

[GenerateBuilder]
public partial record FileShowCommandModel(
    string? Path,
    WriterType? Type);