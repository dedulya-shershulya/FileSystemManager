using FileCopyCommandModel = FileSystemManager.Commands.Models.FileCopyCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileCopyParameterHandlers;

public class FileCopySourceHandler : ParameterHandlerBase<FileCopyCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Source] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileCopyCommandModel.Builder builder)
    {
        builder.WithSource(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}