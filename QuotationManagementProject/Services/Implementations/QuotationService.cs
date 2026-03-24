using QuotationManagementProject.Entities;
using QuotationManagementProject.Infrastructure.Repositories.Interfaces;
using QuotationManagementProject.Services.Interfaces;

namespace QuotationManagementProject.Services.Implementations
{
    public class QuotationService : IQuotationService
    {
        private readonly IQuotationRepository _repository;
        private readonly ITaxCalculator _taxCalculator;
        private readonly IQuoteNumberGenerator _quoteNumberGenerator;

        private readonly IQuoteStatusValidator _statusValidator;

        public QuotationService(
            IQuotationRepository repository,
            ITaxCalculator taxCalculator,
            IQuoteNumberGenerator quoteNumberGenerator,
            IQuoteStatusValidator statusValidator)
        {
            _repository = repository;
            _taxCalculator = taxCalculator;
            _quoteNumberGenerator = quoteNumberGenerator;
            _statusValidator = statusValidator;
        }

        // Create Quotation
        public async Task<int> CreateQuotationAsync(Quotation quotation)
        {
            quotation.CreatedDate = DateTime.Now;
            quotation.QuoteDate = DateTime.Now;
            quotation.ExpiryDate = quotation.QuoteDate.AddDays(30);
            quotation.Status = "Draft";
            quotation.IsDeleted = false;

            if (quotation.ExpiryDate <= quotation.QuoteDate)
                throw new Exception("Expiry date must be greater than quote date.");
            quotation.QuoteNumber = _quoteNumberGenerator.GenerateQuoteNumber();

            decimal subTotal = 0;

            foreach (var item in quotation.LineItems)
            {
                item.LineTotal = item.Quantity * item.UnitPrice - item.Discount;
                subTotal += item.LineTotal;
            }

            quotation.SubTotal = subTotal;
            quotation.Tax = _taxCalculator.CalculateTax(subTotal);
            quotation.TotalAmount = subTotal + quotation.Tax - quotation.DiscountAmount;

            await _repository.AddAsync(quotation);
            await _repository.SaveAsync();

            return quotation.QuoteId;
        }

        // Get All
        public async Task<List<Quotation>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // Get By Id
        public async Task<Quotation?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // Change Status
        public async Task ChangeStatusAsync(int id, string newStatus)
        {
            var quotation = await _repository.GetByIdAsync(id);

            if (quotation == null)
                throw new Exception("Quotation not found");

            if (!_statusValidator.IsValidStatus(newStatus))
                throw new Exception("Invalid status");

            if (!_statusValidator.CanTransition(quotation.Status, newStatus))
                throw new Exception($"Cannot change status from {quotation.Status} to {newStatus}");

            quotation.Status = newStatus;

            _repository.Update(quotation);
            await _repository.SaveAsync();
        }

        // Soft Delete
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var quotation = await _repository.GetByIdAsync(id);

            if (quotation == null)
                return false;

            quotation.IsDeleted = true;

            _repository.Update(quotation);
            await _repository.SaveAsync();

            return true;
        }
    }
}







// using QuotationManagementSystem.Entities;
// using QuotationManagementSystem.Infrastructure.Repositories.Interfaces;
// using QuotationManagementSystem.Application.Interfaces;

// namespace QuotationManagementSystem.Application.Services;

// public class QuotationService : IQuotationService
// {
//     private readonly IQuotationRepository _quotationRepository;

//     // (Dependency Injection)
//     public QuotationService(IQuotationRepository quotationRepository)
//     {
//         _quotationRepository = quotationRepository;
//     }


//     public async Task CreateQuotationAsync(Quotation quotation)
//     {

//         quotation.CreatedDate = DateTime.Now;
//         quotation.QuoteDate = DateTime.Now;
//         quotation.Status = "Draft";

//         // Calculate Total Amount
//         quotation.TotalAmount = quotation.LineItems
//             .Sum(item => item.Quantity * item.UnitPrice - item.Discount);

//         await _quotationRepository.AddAsync(quotation);
//         await _quotationRepository.SaveAsync();
//     }

//     // Change Quotation Status
//     public async Task ChangeStatusAsync(int quoteId, string newStatus)
//     {
//         var quotation = await _quotationRepository.GetByIdAsync(quoteId);

//         if (quotation == null)
//             throw new Exception("Quotation not found");

//         quotation.Status = newStatus;

//         await _quotationRepository.SaveAsync();
//     }
// }