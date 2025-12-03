using FileMoveCommandModel = FileSystemManager.Commands.Models.FileMoveCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileMoveParameterHandlers;

public class FileMoveDestinationHandler : ParameterHandlerBase<FileMoveCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return  "[Destination] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileMoveCommandModel.Builder builder)
    {
        builder.WithDestination(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}