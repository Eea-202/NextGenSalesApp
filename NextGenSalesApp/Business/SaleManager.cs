using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp.Business
{
    public class SaleManager
    {
        public bool ValidateStock(int productId, int requestedQty)
        {
            using (var db = new AppDbContext())
            {
                var product = db.Products.Find(productId);
                if (product == null) return false;
                return product.StockQuantity >= requestedQty;
            }
        }

        public decimal CalculateTotal(List<CartItem> cart)
        {
            return cart.Sum(c => c.UnitPrice * c.Quantity);
        }

        public void CompleteSale(List<CartItem> cart, int userId)
        {
            using (var db = new AppDbContext())
            {
                var sale = new Sale
                {
                    TransactionDate = DateTime.Now,
                    TotalAmount = CalculateTotal(cart),
                    UserId = userId
                };
                db.Sales.Add(sale);
                db.SaveChanges();

                foreach (var item in cart)
                {
                    db.SaleDetails.Add(new SaleDetail
                    {
                        SaleId = sale.SaleId,
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });

                    var product = db.Products.Find(item.ProductId);
                    if (product != null)
                        product.StockQuantity -= item.Quantity;
                }

                db.SaveChanges();
            }
        }
    }
}