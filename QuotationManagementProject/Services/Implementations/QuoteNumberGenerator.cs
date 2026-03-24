using QuotationManagementProject.Services.Interfaces;

namespace QuotationManagementProject.Services.Implementations
{
    public class QuoteNumberGenerator : IQuoteNumberGenerator
    {
        public string GenerateQuoteNumber()
        {
            return $"QTN-{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}