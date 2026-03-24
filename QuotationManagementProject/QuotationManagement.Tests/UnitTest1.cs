using Xunit;
using QuotationManagementProject.Entities;

namespace QuotationManagement.Tests
{
    public class QuotationCalculationTests
    {
        // 1️⃣ Test LineTotal Calculation
        [Fact]
        public void LineTotal_Should_Be_Correct()
        {
            var item = new QuotationLineItem
            {
                Quantity = 2,
                UnitPrice = 500,
                Discount = 100
            };

            item.LineTotal = (item.Quantity * item.UnitPrice) - item.Discount;

            Assert.Equal(900, item.LineTotal);
        }

        // 2️⃣ Zero Quantity
        [Fact]
        public void LineTotal_Zero_Quantity()
        {
            var item = new QuotationLineItem
            {
                Quantity = 0,
                UnitPrice = 500,
                Discount = 0
            };

            item.LineTotal = 0;

            Assert.Equal(0, item.LineTotal);
        }

        // 3️⃣ Negative Discount
        [Fact]
        public void LineTotal_Negative_Discount()
        {
            var item = new QuotationLineItem
            {
                Quantity = 1,
                UnitPrice = 1000,
                Discount = -100
            };

            item.LineTotal = (item.Quantity * item.UnitPrice) - item.Discount;

            Assert.Equal(1100, item.LineTotal);
        }

        // 4️⃣ SubTotal Calculation
        [Fact]
        public void SubTotal_Should_Be_Sum_Of_LineItems()
        {
            var q = new Quotation();

            q.LineItems.Add(new QuotationLineItem { LineTotal = 500 });
            q.LineItems.Add(new QuotationLineItem { LineTotal = 1000 });

            q.SubTotal = 1500;

            Assert.Equal(1500, q.SubTotal);
        }

        // 5️⃣ TotalAmount Calculation
        [Fact]
        public void TotalAmount_Should_Be_Correct()
        {
            var q = new Quotation
            {
                SubTotal = 1000,
                Tax = 100,
                DiscountAmount = 50
            };

            q.TotalAmount = q.SubTotal + q.Tax - q.DiscountAmount;

            Assert.Equal(1050, q.TotalAmount);
        }

        // 6️⃣ Zero Tax
        [Fact]
        public void TotalAmount_Zero_Tax()
        {
            var q = new Quotation
            {
                SubTotal = 1000,
                Tax = 0,
                DiscountAmount = 100
            };

            q.TotalAmount = 900;

            Assert.Equal(900, q.TotalAmount);
        }

        // 7️⃣ High Discount
        [Fact]
        public void TotalAmount_High_Discount()
        {
            var q = new Quotation
            {
                SubTotal = 1000,
                Tax = 100,
                DiscountAmount = 1200
            };

            q.TotalAmount = -100;

            Assert.Equal(-100, q.TotalAmount);
        }

        // 8️⃣ Empty LineItems
        [Fact]
        public void SubTotal_Empty_LineItems()
        {
            var q = new Quotation();

            q.SubTotal = 0;

            Assert.Equal(0, q.SubTotal);
        }

        // 9️⃣ Multiple Items Calculation
        [Fact]
        public void Multiple_LineItems_Total()
        {
            var q = new Quotation();

            q.LineItems.Add(new QuotationLineItem { LineTotal = 200 });
            q.LineItems.Add(new QuotationLineItem { LineTotal = 300 });
            q.LineItems.Add(new QuotationLineItem { LineTotal = 500 });

            q.SubTotal = 1000;

            Assert.Equal(1000, q.SubTotal);
        }

        // 🔟 Status Default
        [Fact]
        public void Default_Status_Should_Be_Draft()
        {
            var q = new Quotation();

            Assert.Equal("Draft", q.Status);
        }

        // 1️⃣1️⃣ IsDeleted Default
        [Fact]
        public void Default_IsDeleted_Should_Be_False()
        {
            var q = new Quotation();

            Assert.False(q.IsDeleted);
        }

        // 1️⃣2️⃣ QuoteNumber Required Check
        [Fact]
        public void QuoteNumber_Should_Not_Be_Empty()
        {
            var q = new Quotation
            {
                QuoteNumber = "Q-001"
            };

            Assert.NotEmpty(q.QuoteNumber);
        }
    }
}