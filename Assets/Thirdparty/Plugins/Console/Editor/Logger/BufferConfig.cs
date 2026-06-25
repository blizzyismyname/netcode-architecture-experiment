namespace CNL
{
    public struct BufferConfig
    {
        public int MainThreadBufferSize { get; set; }
        public int TraceThreadBufferSize { get; set; }

        public static BufferConfig Default => new BufferConfig() 
        {
            MainThreadBufferSize = 1024,
            TraceThreadBufferSize = 1024,
        };
    }
}