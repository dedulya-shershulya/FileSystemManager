using FileRenameCommandModel = FileSystemManager.Commands.Models.FileRenameCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileRenameParameterHandlers;

public class FileRenameNameHandler : ParameterHandlerBase<FileRenameCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Path] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileRenameCommandModel.Builder builder)
    {
        builder.WithName(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}