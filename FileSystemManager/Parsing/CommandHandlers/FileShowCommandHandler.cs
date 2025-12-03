using FileSystemManager.Commands;
using FileSystemManager.Core.Types.Enums;
using FileSystemManager.Core.Writers;
using FileSystemManager.Parsing.ParameterHandlers;
using FileShowCommandModel = FileSystemManager.Commands.Models.FileShowCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class FileShowCommandHandler : CommandHandlerBase<FileShowCommandModel.Builder>
{
    public FileShowCommandHandler(IParameterHandler<FileShowCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new FileShowCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        FileShowCommandModel model = builder.Build();

        return new FileShowCommand(
            model.Path ?? string.Empty,
            model.Type ?? WriterType.Console,
            new WriterFactory());
    }
}