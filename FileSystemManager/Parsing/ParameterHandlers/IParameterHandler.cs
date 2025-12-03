namespace FileSystemManager.Parsing.ParameterHandlers;

public interface IParameterHandler<TCommandBuilder>
{ 
    void Handle(IEnumerator<string> request, TCommandBuilder builder);
    
    string CollectParametersInfo();
}