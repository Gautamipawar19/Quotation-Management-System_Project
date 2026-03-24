using Microsoft.EntityFrameworkCore;
using QuotationManagementProject.Entities;

namespace QuotationManagementProject.Infrastructure.Data
{
    public class QuotationDbContext : DbContext
    {
        public QuotationDbContext(DbContextOptions<QuotationDbContext> options)
            : base(options)
        {
        }
        // DbSets (Tables)

        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<QuotationLineItem> QuotationLineItems { get; set; }
        public DbSet<QuotationTemplate> QuotationTemplates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // Relationship Configuration
            // One Quotation → Many LineItems
            modelBuilder.Entity<Quotation>()
                .HasMany(q => q.LineItems)
                .WithOne(li => li.Quotation)
                .HasForeignKey(li => li.QuoteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Template -> Quotations
            modelBuilder.Entity<Quotation>()
                .HasOne(q => q.Template)
                .WithMany(t => t.Quotations)
                .HasForeignKey(q => q.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Decimal Precision (Financial Safety)

            modelBuilder.Entity<Quotation>()
                .Property(q => q.SubTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Quotation>()
                .Property(q => q.Tax)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Quotation>()
                .Property(q => q.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Quotation>()
                .Property(q => q.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<QuotationLineItem>()
                .Property(li => li.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<QuotationLineItem>()
                .Property(li => li.LineTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<QuotationLineItem>()
                .Property(li => li.Discount)
                .HasPrecision(18, 2);
        }
    }
}