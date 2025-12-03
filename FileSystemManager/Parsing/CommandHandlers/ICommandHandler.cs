using FileSystemManager.Commands;

namespace FileSystemManager.Parsing.CommandHandlers;

public interface ICommandHandler
{
    ICommand? Handle(IEnumerator<string> request);

    string CollectParametersInfo();
}