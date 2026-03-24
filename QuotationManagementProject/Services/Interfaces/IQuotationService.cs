using QuotationManagementProject.Entities;

namespace QuotationManagementProject.Services.Interfaces
{
    public interface IQuotationService
    {
        Task<int> CreateQuotationAsync(Quotation quotation);

        Task<List<Quotation>> GetAllAsync();

        Task<Quotation?> GetByIdAsync(int id);

        Task ChangeStatusAsync(int id, string newStatus);

        Task<bool> SoftDeleteAsync(int id);
    }
}