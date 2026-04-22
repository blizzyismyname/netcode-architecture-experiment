namespace Infrastructure.Networking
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