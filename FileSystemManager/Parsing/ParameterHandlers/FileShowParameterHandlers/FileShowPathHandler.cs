using FileShowCommandModel = FileSystemManager.Commands.Models.FileShowCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileShowParameterHandlers;

public class FileShowPathHandler : ParameterHandlerBase<FileShowCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Path] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileShowCommandModel.Builder builder)
    {
        builder.WithPath(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}