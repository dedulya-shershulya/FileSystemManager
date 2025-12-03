using FileSystemManager.Commands;
using FileSystemManager.Core.Visitors;
using FileSystemManager.Parsing.ParameterHandlers;
using TreeListCommandModel = FileSystemManager.Commands.Models.TreeListCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class TreeListCommandHandler : CommandHandlerBase<TreeListCommandModel.Builder>
{
    public TreeListCommandHandler(IParameterHandler<TreeListCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new TreeListCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        TreeListCommandModel model = builder.Build();

        return new TreeListCommand(new ConsoleFileSystemVisitor(
            depth: model.Depth ?? 1,
            fileSymbol: model.FileSymbol ?? "|->",
            directorySymbol: model.DirectorySymbol ?? "|->",
            spaceSymbol: model.SpaceSymbol ?? "  "));
    }
}