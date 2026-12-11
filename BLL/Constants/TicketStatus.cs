namespace QueueGo.BLL.Constants
{
    public static class TicketStatus
    {
        public const string Waiting = "Waiting";
        public const string Called = "Called";
        public const string Serving = "Serving";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        /// <summary>Allowed transitions: Waiting -> Called -> Serving -> Completed; Waiting/Called/Serving -> Cancelled.</summary>
        private static readonly Dictionary<string, string[]> Transitions = new()
        {
            [Waiting] = new[] { Called, Cancelled },
            [Called] = new[] { Serving, Cancelled },
            [Serving] = new[] { Completed, Cancelled },
            [Completed] = Array.Empty<string>(),
            [Cancelled] = Array.Empty<string>()
        };

        public static bool CanTransition(string from, string to)
            => Transitions.TryGetValue(from, out var next) && next.Contains(to);

        public static bool IsFinal(string status) => status == Completed || status == Cancelled;
    }
}
