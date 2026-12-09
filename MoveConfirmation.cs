namespace ThrowCrapOut;

internal sealed class MoveConfirmation(long deadline)
{
    public const int TimeoutMilliseconds = 5000;
    public bool IsExpired(long now) => now >= deadline;

    public bool Update(long now, bool operationsPending, bool slotsMatch)
    {
        return !IsExpired(now) && !operationsPending && slotsMatch;
    }
}
