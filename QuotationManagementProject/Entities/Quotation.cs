using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuotationManagementProject.Entities
{
    public class Quotation
    {
        [Key]
        public int QuoteId { get; set; }

        [Required]
        [MaxLength(50)]
        public string QuoteNumber { get; set; } = string.Empty;

        [Required]
        public DateTime QuoteDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        // Foreign Key
        [Required]
        public int TemplateId { get; set; }
        
        [ForeignKey("TemplateId")]
        public QuotationTemplate? Template { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft";

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Tax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;

        // Navigation Property
        public ICollection<QuotationLineItem> LineItems { get; set; }
            = new List<QuotationLineItem>();
    }
}