namespace Infrastructure.Networking
{
    public readonly struct Result
    {
        public bool Success { get; }
        public string Message { get; }
        public bool Failed => !Success;

        private Result(bool success, string error)
        {
            Success = success;
            Message = error;
        }

        public static Result Ok() => new(true, null);
        public static Result Fail(string error) => new(false, error);
    }
}
