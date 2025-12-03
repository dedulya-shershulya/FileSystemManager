using FileSystemManager.Core.Types.Enums;
using ConnectCommandModel = FileSystemManager.Commands.Models.ConnectCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.ConnectParameterHandlers;

public class ConnectModeHandler : ParameterHandlerBase<ConnectCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "{ -m Mode } " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, ConnectCommandModel.Builder builder)
    {
        if (request.Current != "-m")
        {
            Next?.Handle(request, builder);
            return;
        }
        
        if (!request.MoveNext())
        {
            return;
        }

        ConnectionMode mode = request.Current switch
        {
            "local" => ConnectionMode.Local,
            _ => ConnectionMode.Local,
        };

        builder.WithMode(mode);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}