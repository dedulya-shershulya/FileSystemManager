using SourceKit.Generators.Builder.Annotations;

namespace FileSystemManager.Commands.Models;

[GenerateBuilder]
public partial record FileCopyCommandModel(
    string? Source,
    string? Destination);