using TreeListCommandModel = FileSystemManager.Commands.Models.TreeListCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.TreeListParameterHandlers;

public class TreeListDepthHandler : ParameterHandlerBase<TreeListCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "{ -d Depth } " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, TreeListCommandModel.Builder builder)
    {
        if (request.Current != "-d")
        {
            Next?.Handle(request, builder);
            return;
        }
        
        if (!request.MoveNext())
        {
            return;
        }

        builder.WithDepth(int.Parse(request.Current));
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}