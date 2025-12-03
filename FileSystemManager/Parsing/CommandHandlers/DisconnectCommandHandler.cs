using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;
using DisconnectCommandModel = FileSystemManager.Commands.Models.DisconnectCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class DisconnectCommandHandler : CommandHandlerBase<DisconnectCommandModel.Builder>
{
    public DisconnectCommandHandler(IParameterHandler<DisconnectCommandModel.Builder> parameterHandler)
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new DisconnectCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        DisconnectCommandModel model = builder.Build();
        
        return new DisconnectCommand();
    }
}