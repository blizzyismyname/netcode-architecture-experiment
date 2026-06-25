namespace CNL
{
    internal struct LogEntry
    {
        public LogType LogType;
        public long TimeStamp;
        public string Caller;
        public string Message;
        public string StackTrace;
    }
}