using FileSystemManager.Commands;
using FileSystemManager.Parsing.CommandParsers;

namespace FileSystemManager.Parsing;

public class ConsoleParser
{
    private readonly ICommandParser _parser;

    public ConsoleParser(ICommandParser parser)
    {
        _parser = parser;
    }

    public ICommand? Parse(IEnumerable<string> args)
    {
        using IEnumerator<string> request = args.GetEnumerator();
        ICommand? command = null;
        
        if (request.MoveNext())
        {
            command = _parser.Parse(request);
        }
        
        return command;
    }

    public string CollectCommandsInfo()
    {
        return _parser.CollectCommandsInfo("");
    }
}