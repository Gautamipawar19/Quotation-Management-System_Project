using QuotationManagementProject.Services.Interfaces;

namespace QuotationManagementProject.Services.Implementations
{
    public class TaxCalculator : ITaxCalculator
    {
        private const decimal TaxRate = 0.18m; // 18% GST

        public decimal CalculateTax(decimal amount)
        {
            return amount * TaxRate;
        }
    }
}