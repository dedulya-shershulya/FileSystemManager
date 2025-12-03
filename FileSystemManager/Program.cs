using FileSystemManager.Commands;
using FileSystemManager.Core.Contexts;
using FileSystemManager.Core.FileSystems;
using FileSystemManager.Core.Types.Results;
using FileSystemManager.Parsing;

var factory = new ParserChainFactory();
var parser = new ConsoleParser(factory.Create());
var context = new FileSystemContext(new NullFileSystem());
string commandsInfo = parser.CollectCommandsInfo();
Console.Clear();

while (true)
{
    string? line = Console.ReadLine();
    
    if (line == null) continue;
    
    ICommand? command = parser.Parse(line
        .Split(' ', StringSplitOptions.RemoveEmptyEntries));

    if (command == null)
    { 
        Console.WriteLine("No matching command found. Try again");
        Console.WriteLine(commandsInfo);
        continue;
    }
    
    ExecutionResult result = command.Execute(context);
    
    switch (result)
    {
        case ExecutionResult.Success success:
            Console.WriteLine(success.Message);
            break;
        case ExecutionResult.Failure failure:
            Console.WriteLine("Failure: " + failure.Message);
            break;
    }
}