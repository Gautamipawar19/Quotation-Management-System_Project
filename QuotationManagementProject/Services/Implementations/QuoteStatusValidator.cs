using QuotationManagementProject.Services.Interfaces;

namespace QuotationManagementProject.Services.Implementations
{
    public class QuoteStatusValidator : IQuoteStatusValidator
    {
        private readonly Dictionary<string, List<string>> _allowedTransitions =
            new()
            {
                { "Draft", new() { "Sent" } },
                { "Sent", new() { "Viewed", "Expired" } },
                { "Viewed", new() { "Accepted", "Rejected", "Expired" } },
                { "Accepted", new() },
                { "Rejected", new() },
                { "Expired", new() }
            };

        public bool CanTransition(string currentStatus, string nextStatus)
        {
            return _allowedTransitions.ContainsKey(currentStatus)
                   && _allowedTransitions[currentStatus].Contains(nextStatus);
        }

        public bool IsValidStatus(string status)
        {
            return _allowedTransitions.ContainsKey(status);
        }
    }
}