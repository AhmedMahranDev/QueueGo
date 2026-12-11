namespace QueueGo.BLL.Exceptions
{
    /// <summary>A business rule was violated (shown to the user as a friendly message).</summary>
    public class QueueBusinessException : Exception
    {
        public QueueBusinessException(string message) : base(message) { }
    }

    /// <summary>The requested record does not exist.</summary>
    public class QueueNotFoundException : Exception
    {
        public QueueNotFoundException(string message) : base(message) { }
    }
}
