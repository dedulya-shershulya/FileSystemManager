using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;
using FileCopyCommandModel = FileSystemManager.Commands.Models.FileCopyCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class FileCopyCommandHandler : CommandHandlerBase<FileCopyCommandModel.Builder>
{
    public FileCopyCommandHandler(IParameterHandler<FileCopyCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new FileCopyCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        
        FileCopyCommandModel model = builder.Build();

        return new FileCopyCommand(
            model.Source ?? string.Empty,
            model.Destination ?? string.Empty);
    }
}