using TreeGoToCommandModel = FileSystemManager.Commands.Models.TreeGoToCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.TreeGoToParameterHandlers;

public class TreeGoToPathHandler : ParameterHandlerBase<TreeGoToCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[Path] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, TreeGoToCommandModel.Builder builder)
    {
        builder.WithPath(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}