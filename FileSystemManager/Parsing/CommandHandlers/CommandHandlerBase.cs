using FileSystemManager.Commands;
using FileSystemManager.Parsing.ParameterHandlers;

namespace FileSystemManager.Parsing.CommandHandlers;

public abstract class CommandHandlerBase<TCommandBuilder> : ICommandHandler
{
    protected readonly IParameterHandler<TCommandBuilder> ParameterHandler;

    protected CommandHandlerBase(IParameterHandler<TCommandBuilder> parameterHandler)
    {
        ParameterHandler = parameterHandler;
    }
    
    public string CollectParametersInfo()
    {
        return ParameterHandler.CollectParametersInfo();
    }

    public abstract ICommand? Handle(IEnumerator<string> request);
}