namespace FileSystemManager.Parsing.ParameterHandlers;

public abstract class ParameterHandlerBase<TCommandBuilder> : IParameterHandler<TCommandBuilder>
{
    protected ParameterHandlerBase<TCommandBuilder>? Next { get; private set; }

    public ParameterHandlerBase<TCommandBuilder> AddNext(ParameterHandlerBase<TCommandBuilder> next)
    {
        if (Next == null)
        {
            Next = next;
        }
        else
        {
            Next.AddNext(next);
        }

        return this;
    }

    public abstract string CollectParametersInfo();

    public abstract void Handle(IEnumerator<string> request, TCommandBuilder builder);
}