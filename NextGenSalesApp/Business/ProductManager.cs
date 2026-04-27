using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp.Business
{
    public class ProductManager
    {
        public List<Product> GetAllProducts()
        {
            using (var db = new AppDbContext())
            {
                return db.Products.ToList();
            }
        }

        public bool AddProduct(Product product)
        {
            if (product.UnitPrice <= 0 || product.StockQuantity < 0)
                return false;

            using (var db = new AppDbContext())
            {
                db.Products.Add(product);
                db.SaveChanges();
                return true;
            }
        }

        public bool UpdateProduct(Product product)
        {
            if (product.UnitPrice <= 0 || product.StockQuantity < 0)
                return false;

            using (var db = new AppDbContext())
            {
                db.Products.Update(product);
                db.SaveChanges();
                return true;
            }
        }

        public void DeleteProduct(int id)
        {
            using (var db = new AppDbContext())
            {
                var product = db.Products.Find(id);
                if (product != null)
                {
                    db.Products.Remove(product);
                    db.SaveChanges();
                }
            }
        }
    }
}