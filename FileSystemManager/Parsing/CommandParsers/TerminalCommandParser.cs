using FileSystemManager.Commands;
using FileSystemManager.Parsing.CommandHandlers;

namespace FileSystemManager.Parsing.CommandParsers;

public class TerminalCommandParser: CommandParserBase
{
    private readonly string _commandName;
    private readonly ICommandHandler _handler;

    public TerminalCommandParser(
        string commandName,
        ICommandHandler handler)
    {
        _commandName = commandName;
        _handler = handler;
    }

    public override ICommand? Parse(IEnumerator<string> request)
    {
        if (request.Current != _commandName)
        {
            return Next?.Parse(request);
        }

        return _handler.Handle(request);
    }

    public override string CollectCommandsInfo(string request)
    {
        return request + " " + _commandName + " " + _handler.CollectParametersInfo()
               + '\n' + Next?.CollectCommandsInfo(request) ;
    }
}