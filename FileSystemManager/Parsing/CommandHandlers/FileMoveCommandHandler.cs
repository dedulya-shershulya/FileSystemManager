using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;
using FileMoveCommandModel = FileSystemManager.Commands.Models.FileMoveCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class FileMoveCommandHandler : CommandHandlerBase<FileMoveCommandModel.Builder>
{
    public FileMoveCommandHandler(IParameterHandler<FileMoveCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new FileMoveCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        FileMoveCommandModel model = builder.Build();

        return new FileMoveCommand(
            model.Source ?? string.Empty,
            model.Destination ?? string.Empty);
    }
}