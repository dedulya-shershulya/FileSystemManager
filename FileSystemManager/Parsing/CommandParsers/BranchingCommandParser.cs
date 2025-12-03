using FileSystemManager.Commands;

namespace FileSystemManager.Parsing.CommandParsers;

public class BranchingCommandParser : CommandParserBase
{
    private readonly string _commandName;

    private readonly ICommandParser _nextLevel;

    public BranchingCommandParser(
        string commandName,
        ICommandParser nextLevel)
    {
        _commandName = commandName;
        _nextLevel = nextLevel;
    }

    public override ICommand? Parse(IEnumerator<string> request)
    {
        if (request.Current != _commandName)
        {
            return Next?.Parse(request);
        }

        return !request.MoveNext() 
            ? null 
            : _nextLevel.Parse(request);
    }

    public override string CollectCommandsInfo(string request)
    {
        return request + _nextLevel.CollectCommandsInfo(request + " " + _commandName) +
               "\n" + Next?.CollectCommandsInfo(request);
    }
}