using FileCopyCommandModel = FileSystemManager.Commands.Models.FileCopyCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileCopyParameterHandlers;

public class FileCopyDestinationHandler : ParameterHandlerBase<FileCopyCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return  "[Destination] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileCopyCommandModel.Builder builder)
    {
        builder.WithDestination(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}