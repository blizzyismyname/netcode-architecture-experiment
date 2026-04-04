namespace Infrastructure.Networking
{
    public readonly struct NetworkErrorEvent
    {
        public Result Result { get; }

        public NetworkErrorEvent(Result result) { Result = result; }
    }
}