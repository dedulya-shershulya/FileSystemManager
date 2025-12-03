using SourceKit.Generators.Builder.Annotations;

namespace FileSystemManager.Commands.Models;

[GenerateBuilder]
public partial record TreeGoToCommandModel(
    string? Path);