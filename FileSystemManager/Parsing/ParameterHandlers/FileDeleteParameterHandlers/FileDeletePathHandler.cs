using FileDeleteCommandModel = FileSystemManager.Commands.Models.FileDeleteCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileDeleteParameterHandlers;

public class FileDeletePathHandler : ParameterHandlerBase<FileDeleteCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Path] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileDeleteCommandModel.Builder builder)
    {
        builder.WithPath(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}