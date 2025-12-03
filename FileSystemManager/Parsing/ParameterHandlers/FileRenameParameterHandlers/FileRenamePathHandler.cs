using FileRenameCommandModel = FileSystemManager.Commands.Models.FileRenameCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileRenameParameterHandlers;

public class FileRenamePathHandler : ParameterHandlerBase<FileRenameCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Name] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileRenameCommandModel.Builder builder)
    {
        builder.WithPath(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}