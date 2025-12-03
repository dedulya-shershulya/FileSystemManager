using FileSystemManager.Commands;

namespace FileSystemManager.Parsing.CommandParsers;

public interface ICommandParser
{
    ICommand? Parse(IEnumerator<string> request);
    
    ICommandParser AddNext(ICommandParser commandParser);
    
    string CollectCommandsInfo(string request);
}