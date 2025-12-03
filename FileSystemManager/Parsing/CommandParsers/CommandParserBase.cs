using FileSystemManager.Commands;

namespace FileSystemManager.Parsing.CommandParsers;

public abstract class CommandParserBase : ICommandParser
{
    protected ICommandParser? Next { get; private set; }

    public ICommandParser AddNext(ICommandParser commandParser)
    {
        if (Next == null)
        {
            Next = commandParser;
        }
        else
        {
            Next.AddNext(commandParser);
        }

        return this;
    }

    public abstract ICommand? Parse(IEnumerator<string> request);
    public abstract string CollectCommandsInfo(string request);
}