using FileSystemManager.Parsing.CommandHandlers;
using FileSystemManager.Parsing.CommandParsers;
using FileSystemManager.Parsing.ParameterHandlers.ConnectParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.DisconnectParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.FileCopyParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.FileDeleteParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.FileMoveParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.FileRenameParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.FileShowParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.TreeGoToParameterHandlers;
using FileSystemManager.Parsing.ParameterHandlers.TreeListParameterHandlers;

namespace FileSystemManager.Parsing;

public class ParserChainFactory
{
    public ICommandParser Create()
    {
        var connectParameterChain = new ConnectAddressHandler()
            .AddNext(new ConnectModeHandler());

        var disconnectParameterChain = new DisconnectEmptyHandler();

        var fileCopyParameterChain = new FileCopySourceHandler()
            .AddNext(new FileCopyDestinationHandler());

        var fileDeleteParameterChain = new FileDeletePathHandler();
        
        var fileModeParameterChain = new FileMoveSourceHandler()
            .AddNext(new FileMoveDestinationHandler());

        var fileRenameParameterChain = new FileRenamePathHandler()
            .AddNext(new FileRenameNameHandler());

        var fileShowParameterChain = new FileShowPathHandler()
            .AddNext(new FileShowModeHandler());

        var treeGoToParameterChain = new TreeGoToPathHandler();

        var treeListParameterChain = new TreeListDepthHandler();

        var connectCommand = new TerminalCommandParser(
            "connect",
            new ConnectCommandHandler(connectParameterChain));
        
        var disconnectCommand = new TerminalCommandParser(
            "disconnect",
            new DisconnectCommandHandler(disconnectParameterChain));

        var treeCommand = new TerminalCommandParser(
                "goto",
                new TreeGoToCommandHandler(treeGoToParameterChain))
            .AddNext(new TerminalCommandParser(
                "list",
                new TreeListCommandHandler(treeListParameterChain)));

        var fileCommand = new TerminalCommandParser(
                "copy",
                new FileCopyCommandHandler(fileCopyParameterChain))
            .AddNext(new TerminalCommandParser(
                "delete",
                new FileDeleteCommandHandler(fileDeleteParameterChain)))
            .AddNext(new TerminalCommandParser(
                "move",
                new FileMoveCommandHandler(fileModeParameterChain)))
            .AddNext(new TerminalCommandParser(
                "rename",
                new FileRenameCommandHandler(fileRenameParameterChain)))
            .AddNext(new TerminalCommandParser(
                "show",
                new FileShowCommandHandler(fileShowParameterChain)));

        return connectCommand
            .AddNext(new BranchingCommandParser("tree", treeCommand))
            .AddNext(new BranchingCommandParser("file", fileCommand))
            .AddNext(disconnectCommand);
    }
}