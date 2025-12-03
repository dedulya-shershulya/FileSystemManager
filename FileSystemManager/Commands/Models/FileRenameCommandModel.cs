using SourceKit.Generators.Builder.Annotations;

namespace FileSystemManager.Commands.Models;

[GenerateBuilder]
public partial record FileRenameCommandModel(
    string? Path,
    string? Name);