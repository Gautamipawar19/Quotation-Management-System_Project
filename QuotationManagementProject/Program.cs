using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuotationManagementProject.Entities;
using QuotationManagementProject.Infrastructure.Data;
using QuotationManagementProject.Infrastructure.Repositories.Implementation;
using QuotationManagementProject.Infrastructure.Repositories.Interfaces;
using QuotationManagementProject.Services.Interfaces;
using QuotationManagementProject.Services.Implementations;

namespace QuotationManagementProject
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            // Register DbContext
            services.AddDbContext<QuotationDbContext>(options =>
                options.UseSqlServer(
                    @"Server=localhost\SQLEXPRESS;
                      Database=QuotationManagementDB;
                      Trusted_Connection=True;
                      TrustServerCertificate=True;"));

            // Register Dependencies
            services.AddScoped<IQuotationRepository, QuotationRepository>();
            services.AddScoped<ITaxCalculator, TaxCalculator>();
            services.AddScoped<IQuoteNumberGenerator, QuoteNumberGenerator>();
            services.AddScoped<IQuotationService, QuotationService>();
            services.AddScoped<IQuoteStatusValidator, QuoteStatusValidator>();

            var provider = services.BuildServiceProvider();
            var service = provider.GetRequiredService<IQuotationService>();
            var context = provider.GetRequiredService<QuotationDbContext>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("QUOTATION MANAGEMENT SYSTEM");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("1. Create New Quotation");
                Console.WriteLine("2. View All Quotations");
                Console.WriteLine("3. Search Quotation By Id");
                Console.WriteLine("4. Change Quotation Status");
                Console.WriteLine("5. Soft Delete Quotation");
                Console.WriteLine("6. Create Template");
                Console.WriteLine("0. Exit");
                Console.Write("Select Option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await CreateQuotation(service);
                        break;

                    case "2":
                        await ViewAll(service);
                        break;

                    case "3":
                        await SearchById(service);
                        break;

                    case "4":
                        await ChangeStatus(service);
                        break;

                    case "5":
                        await SoftDelete(service);
                        break;

                    case "6":
                        await CreateTemplate(context);
                        break;

                    case "0":
                        return;
                }
            }
        }

        // CREATE TEMPLATE
        static async Task CreateTemplate(QuotationDbContext context)
        {
            var template = new QuotationTemplate();

            Console.Write("Template Name: ");
            template.TemplateName = Console.ReadLine()!;

            Console.Write("Company Name: ");
            template.CompanyName = Console.ReadLine()!;

            Console.Write("Email: ");
            template.Email = Console.ReadLine()!;

            Console.Write("Contact Number: ");
            template.ContactNumber = Console.ReadLine()!;

            Console.Write("Address: ");
            template.CompanyAddress = Console.ReadLine()!;

            Console.Write("Terms: ");
            template.TermsAndConditions = Console.ReadLine()!;

            context.QuotationTemplates.Add(template);
            await context.SaveChangesAsync();

            Console.WriteLine("Template Created!");
            Console.ReadKey();
        }

        // CREATE
        static async Task CreateQuotation(IQuotationService service)
        {
            var quotation = new Quotation();

            Console.Write("Enter Template Id: ");
            quotation.TemplateId = int.Parse(Console.ReadLine()!);

            Console.Write("Enter Discount Amount: ");
            quotation.DiscountAmount = decimal.Parse(Console.ReadLine()!);

            while (true)
            {
                Console.Write("Enter Product Name (or type 'done'): ");
                string? name = Console.ReadLine();

                if (name?.ToLower() == "done")
                    break;

                Console.Write("Enter Quantity: ");
                int qty = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Unit Price: ");
                decimal price = decimal.Parse(Console.ReadLine()!);

                quotation.LineItems.Add(new QuotationLineItem
                {
                    ItemDescription = name!,
                    Quantity = qty,
                    UnitPrice = price,
                    Discount = 0
                });
            }

            await service.CreateQuotationAsync(quotation);

            Console.WriteLine("\nQuotation Created Successfully!");
            Console.ReadKey();
        }

        // READ ALL
        static async Task ViewAll(IQuotationService service)
        {
            var all = await service.GetAllAsync();

            foreach (var q in all)
            {
                Console.WriteLine($"Id: {q.QuoteId}");
                Console.WriteLine($"Quote No: {q.QuoteNumber}");
                Console.WriteLine($"Total Amount: {q.TotalAmount}");
                Console.WriteLine($"Status: {q.Status}");
            }

            Console.ReadKey();
        }

        // SEARCH BY ID
        static async Task SearchById(IQuotationService service)
        {
            Console.Write("Enter Quotation Id: ");
            int id = int.Parse(Console.ReadLine()!);

            var quotation = await service.GetByIdAsync(id);

            if (quotation == null)
            {
                Console.WriteLine("Quotation Not Found");
            }
            else
            {
                Console.WriteLine("------------------------------------");
                Console.WriteLine($"Quote Number: {quotation.QuoteNumber}");
                Console.WriteLine($"Status: {quotation.Status}");
                Console.WriteLine($"Total Amount: {quotation.TotalAmount}");
                Console.WriteLine("Line Items:");

                foreach (var item in quotation.LineItems)
                {
                    Console.WriteLine($" - {item.ItemDescription} | Qty: {item.Quantity} | Price: {item.UnitPrice} | Total: {item.LineTotal}");
                }
            }

            Console.ReadKey();
        }

        // UPDATE STATUS
        static async Task ChangeStatus(IQuotationService service)
        {
            try
            {
                Console.Write("Enter Quotation Id: ");
                int id = int.Parse(Console.ReadLine()!);

                Console.WriteLine("Allowed Status: Draft, Sent, Viewed, Accepted, Rejected, Expired");
                Console.Write("Enter New Status: ");
                string status = Console.ReadLine()!;

                await service.ChangeStatusAsync(id, status);

                Console.WriteLine("Status Updated Successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.ReadKey();
        }

        // SOFT DELETE
        static async Task SoftDelete(IQuotationService service)
        {
            Console.Write("Enter Quotation Id: ");
            int id = int.Parse(Console.ReadLine()!);

            bool deleted = await service.SoftDeleteAsync(id);

            Console.WriteLine(deleted ? "Deleted Successfully!" : "Quotation Not Found");
            Console.ReadKey();
        }
    }
}












// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using QuotationManagementProject.Entities;
// using QuotationManagementProject.Infrastructure.Data;
// using QuotationManagementProject.Infrastructure.Repositories.Implementation;
// using QuotationManagementProject.Infrastructure.Repositories.Interfaces;
// using QuotationManagementProject.Services.Interfaces;
// using QuotationManagementProject.Services.Implementations;

// namespace QuotationManagementProject
// {
//     internal class Program
//     {
//         static async Task Main(string[] args)
//         {
//             var services = new ServiceCollection();

//             // Register DbContext
//             services.AddDbContext<QuotationDbContext>(options =>
//                 options.UseSqlServer(
//                     @"Server=localhost\SQLEXPRESS;
//                       Database=QuotationManagementDB;
//                       Trusted_Connection=True;
//                       TrustServerCertificate=True;"));

//             // Register Repository
//             services.AddScoped<IQuotationRepository, QuotationRepository>();

//             // Register Helper Services
//             services.AddScoped<ITaxCalculator, TaxCalculator>();
//             services.AddScoped<IQuoteNumberGenerator, QuoteNumberGenerator>();

//             // Register Main Service
//             services.AddScoped<IQuotationService, QuotationService>();

//             var provider = services.BuildServiceProvider();
//             var service = provider.GetRequiredService<IQuotationService>();


//             // Console Menu Loop
//             while (true)
//             {
//                 Console.Clear();
//                 Console.WriteLine("QUOTATION MANAGEMENT SYSTEM");
//                 Console.WriteLine("1. Create Quotation");
//                 Console.WriteLine("2. View All Quotations");
//                 Console.WriteLine("3. Search By Id");
//                 Console.WriteLine("4. Change Status");
//                 Console.WriteLine("5. Soft Delete");
//                 Console.WriteLine("0. Exit");
//                 Console.Write("Select Option: ");

//                 var choice = Console.ReadLine();

//                 switch (choice)
//                 {
//                     case "1":
//                         await CreateQuotation(service);
//                         break;

//                     case "2":
//                         var all = await service.GetAllAsync();
//                         foreach (var q in all)
//                         {
//                             Console.WriteLine($"{q.QuoteId} | {q.QuoteNumber} | {q.TotalAmount} | {q.Status}");
//                         }
//                         Console.ReadKey();
//                         break;

//                     case "3":
//                         Console.Write("Enter Quotation Id: ");
//                         int id = int.Parse(Console.ReadLine()!);
//                         var quotation = await service.GetByIdAsync(id);

//                         if (quotation == null)
//                             Console.WriteLine("Quotation Not Found");
//                         else
//                             Console.WriteLine($"Quote No: {quotation.QuoteNumber}");

//                         Console.ReadKey();
//                         break;

//                     case "4":
//                         Console.Write("Enter Quotation Id: ");
//                         int updateId = int.Parse(Console.ReadLine()!);

//                         Console.Write("Enter New Status: ");
//                         string status = Console.ReadLine()!;

//                         await service.ChangeStatusAsync(updateId, status);
//                         Console.WriteLine("Status Updated Successfully");
//                         Console.ReadKey();
//                         break;

//                     case "5":
//                         Console.Write("Enter Quotation Id: ");
//                         int deleteId = int.Parse(Console.ReadLine()!);

//                         bool deleted = await service.SoftDeleteAsync(deleteId);

//                         Console.WriteLine(deleted ? "Deleted Successfully" : "Not Found");
//                         Console.ReadKey();
//                         break;

//                     case "0":
//                         return;
//                 }
//             }
//         }

//         // CREATE QUOTATION METHOD
//         static async Task CreateQuotation(IQuotationService service)
//         {
//             var quotation = new Quotation();

//             Console.Write("Enter Discount Amount: ");
//             quotation.DiscountAmount = decimal.Parse(Console.ReadLine()!);

//             while (true)
//             {
//                 Console.Write("Enter Product Name (or type 'done'): ");
//                 string? name = Console.ReadLine();

//                 if (name?.ToLower() == "done")
//                     break;

//                 Console.Write("Enter Quantity: ");
//                 int qty = int.Parse(Console.ReadLine()!);

//                 Console.Write("Enter Unit Price: ");
//                 decimal price = decimal.Parse(Console.ReadLine()!);

//                 quotation.LineItems.Add(new QuotationLineItem
//                 {
//                     ItemDescription = name!,
//                     Quantity = qty,
//                     UnitPrice = price,
//                     Discount = 0
//                 });
//             }

//             await service.CreateQuotationAsync(quotation);

//             Console.WriteLine("Quotation Created Successfully!");
//             Console.ReadKey();
//         }
//     }
// }



