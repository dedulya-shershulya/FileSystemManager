using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;
using FileRenameCommandModel = FileSystemManager.Commands.Models.FileRenameCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class FileRenameCommandHandler : CommandHandlerBase<FileRenameCommandModel.Builder>
{
    public FileRenameCommandHandler(IParameterHandler<FileRenameCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new FileRenameCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        FileRenameCommandModel model = builder.Build();

        return new FileRenameCommand(
            model.Path ?? string.Empty,
            model.Name ?? "New File");
    }
}