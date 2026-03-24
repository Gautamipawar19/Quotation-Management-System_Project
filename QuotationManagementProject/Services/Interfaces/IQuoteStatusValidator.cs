namespace QuotationManagementProject.Services.Interfaces
{
    public interface IQuoteStatusValidator
    {
        bool CanTransition(string currentStatus, string nextStatus);
        bool IsValidStatus(string status);
    }
}