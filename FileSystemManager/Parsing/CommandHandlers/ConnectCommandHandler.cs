using FileSystemManager.Commands;
using FileSystemManager.Core.FileSystems;
using FileSystemManager.Core.Types.Enums;
using FileSystemManager.Parsing.ParameterHandlers;
using ConnectCommandModel = FileSystemManager.Commands.Models.ConnectCommandModel;

namespace FileSystemManager.Parsing.CommandHandlers;

public class ConnectCommandHandler : CommandHandlerBase<ConnectCommandModel.Builder>
{
    public ConnectCommandHandler(IParameterHandler<ConnectCommandModel.Builder> parameterHandler) 
        : base(parameterHandler)
    { }

    public override ICommand? Handle(IEnumerator<string> request)
    {
        var builder = new ConnectCommandModel.Builder();
        if (request.MoveNext())
        {
            ParameterHandler.Handle(request, builder);
        }
        ConnectCommandModel model = builder.Build();
        
        return new ConnectCommand(
            model.Address ?? string.Empty,
            model.Mode ?? ConnectionMode.Local,
            new FileSystemFactory());
    }
}