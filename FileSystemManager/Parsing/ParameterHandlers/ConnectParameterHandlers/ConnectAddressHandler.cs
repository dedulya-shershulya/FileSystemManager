using ConnectCommandModel = FileSystemManager.Commands.Models.ConnectCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.ConnectParameterHandlers;

public class ConnectAddressHandler : ParameterHandlerBase<ConnectCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "[AbsolutePath] " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, ConnectCommandModel.Builder builder)
    {
        builder.WithAddress(request.Current);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}