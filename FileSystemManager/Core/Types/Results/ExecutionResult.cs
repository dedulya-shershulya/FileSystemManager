namespace FileSystemManager.Core.Types.Results;

public abstract record ExecutionResult()
{
    public sealed record Success(string Message) :  ExecutionResult;
    
    public sealed record Failure(string Message) : ExecutionResult;
}