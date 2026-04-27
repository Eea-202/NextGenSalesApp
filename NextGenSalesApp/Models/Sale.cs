namespace NextGenSalesApp.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int UserId { get; set; }
    }
}