using DisconnectCommandModel = FileSystemManager.Commands.Models.DisconnectCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.DisconnectParameterHandlers;

public class DisconnectEmptyHandler : ParameterHandlerBase<DisconnectCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "";
    }

    public override void Handle(IEnumerator<string> request, DisconnectCommandModel.Builder builder)
    {
        Next?.Handle(request, builder);
    }
}