using SourceKit.Generators.Builder.Annotations;

namespace FileSystemManager.Commands.Models;

[GenerateBuilder]
public partial record TreeListCommandModel(
    int? Depth,
    string? FileSymbol,
    string? DirectorySymbol,
    string? SpaceSymbol);