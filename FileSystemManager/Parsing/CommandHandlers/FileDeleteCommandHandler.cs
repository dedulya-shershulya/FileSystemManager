using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;
using FileDeleteCommandModel = FileSystemManager.Commands.Models.FileDeleteCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class FileDeleteCommandHandler : CommandHandlerBase<FileDeleteCommandModel.Builder>
{
    public FileDeleteCommandHandler(IParameterHandler<FileDeleteCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new FileDeleteCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        FileDeleteCommandModel model = builder.Build();

        return new FileDeleteCommand(
            model.Path ?? string.Empty);
    }
}