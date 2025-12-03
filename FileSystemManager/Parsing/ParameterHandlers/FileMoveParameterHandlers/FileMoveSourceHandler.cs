using FileMoveCommandModel = FileSystemManager.Commands.Models.FileMoveCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileMoveParameterHandlers;

public class FileMoveSourceHandler : ParameterHandlerBase<FileMoveCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Source] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileMoveCommandModel.Builder builder)
    {
        builder.WithSource(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}