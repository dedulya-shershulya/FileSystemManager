using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;
using TreeGoToCommandModel = FileSystemManager.Commands.Models.TreeGoToCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class TreeGoToCommandHandler : CommandHandlerBase<TreeGoToCommandModel.Builder>
{
    public TreeGoToCommandHandler(IParameterHandler<TreeGoToCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new TreeGoToCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        TreeGoToCommandModel model = builder.Build();

        return new TreeGoToCommand(
            model.Path ?? string.Empty);
    }
}