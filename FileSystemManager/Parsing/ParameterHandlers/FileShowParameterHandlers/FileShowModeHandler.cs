using FileSystemManager.Core.Types.Enums;
using FileShowCommandModel = FileSystemManager.Commands.Models.FileShowCommandModel;

namespace FileSystemManager.Parsing.ParameterHandlers.FileShowParameterHandlers;

public class FileShowModeHandler : ParameterHandlerBase<FileShowCommandModel.Builder>
{
    public override string CollectParametersInfo()
    {
        return "{ -m Mode } " + Next?.CollectParametersInfo();
    }

    public override void Handle(IEnumerator<string> request, FileShowCommandModel.Builder builder)
    {
        if (request.Current != "-m")
        {
            Next?.Handle(request, builder);
            return;
        }
        
        if (!request.MoveNext())
        {
            return;
        }

        WriterType type = request.Current switch
        {
            "console" => WriterType.Console,
            _ => WriterType.Console,
        };

        builder.WithType(type);
        
        if (request.MoveNext())
        {
            Next?.Handle(request, builder);
        }
    }
}