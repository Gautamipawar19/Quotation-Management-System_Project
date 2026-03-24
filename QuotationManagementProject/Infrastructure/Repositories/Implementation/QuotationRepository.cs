using Microsoft.EntityFrameworkCore;
using QuotationManagementProject.Infrastructure.Data;
using QuotationManagementProject.Infrastructure.Repositories.Interfaces;
using QuotationManagementProject.Entities;

namespace QuotationManagementProject.Infrastructure.Repositories.Implementation
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly QuotationDbContext _context;

        public QuotationRepository(QuotationDbContext context)
        {
            _context = context;
        }

        
        // Create
        
        public async Task AddAsync(Quotation quotation)
        {
            await _context.Quotations.AddAsync(quotation);
        }

        
        // Read - Get All (Soft Delete Supported)
        
        public async Task<List<Quotation>> GetAllAsync()
        {
            return await _context.Quotations
                .Include(q => q.LineItems)
                .Include(q => q.Template) 
                .Where(q => !q.IsDeleted)
                .ToListAsync();
        }

        
        // Read - Get By Id
        public async Task<Quotation?> GetByIdAsync(int id)
        {
            return await _context.Quotations
                .Include(q => q.Template) 
                .Include(q => q.LineItems)
                .FirstOrDefaultAsync(q => q.QuoteId == id && !q.IsDeleted);
        }

       
        // Update
        
        public void Update(Quotation quotation)
        {
            _context.Quotations.Update(quotation);
        }

        // Save Changes
       
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}








// using Microsoft.EntityFrameworkCore;
// using QuotationManagementProject.Data;
// using QuotationManagementProject.Models;
// using QuotationManagementProject.Repositories.Interfaces;

// namespace QuotationManagementProject.Repositories.Implementation
// {
//     public class QuotationRepository : IQuotationRepository
//     {
//         private readonly QuotationDbContext _context;

//         public QuotationRepository(QuotationDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<List<Quotation>> GetAllAsync()
//         {
//             return await _context.Quotations
//                 .Include(q => q.LineItems)
//                 .Where(q => !q.IsDeleted)   // small improvement (soft delete support)
//                 .ToListAsync();
//         }

//         public async Task<Quotation?> GetByIdAsync(int id)
//         {
//             return await _context.Quotations
//                 .Include(q => q.LineItems)
//                 .FirstOrDefaultAsync(q => q.QuotationId == id && !q.IsDeleted);
//         }

//         public async Task AddAsync(Quotation quotation)
//         {
//             await _context.Quotations.AddAsync(quotation);
//         }

//         public async Task SaveAsync()
//         {
//             await _context.SaveChangesAsync();
//         }
//     }
// }