namespace Infrastructure.EventBus
{
    public readonly struct NetworkErrorEvent
    {
        public Utils.Result Result { get; }

        public NetworkErrorEvent(Utils.Result result)
        {
            Result = result;
        }
    }
}