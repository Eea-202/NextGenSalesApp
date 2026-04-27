using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var db = new AppDbContext())
            {
                if (!db.Users.Any())
                {
                    db.Users.AddRange(
                        new AppUser { Username = "admin", PasswordHash = "1234", Role = "Admin" },
                        new AppUser { Username = "staff1", PasswordHash = "1234", Role = "Staff" },
                        new AppUser { Username = "staff2", PasswordHash = "1234", Role = "Staff" }
                    );
                    db.SaveChanges();
                }

                if (!db.Products.Any())
                {
                    db.Products.AddRange(
                        // Smartphones - Apple
                        new Product { Name = "iPhone 15 Pro Max 256GB", Category = "Smartphone", UnitPrice = 1299.99m, StockQuantity = 25, Barcode = "AP001" },
                        new Product { Name = "iPhone 15 Pro Max 512GB", Category = "Smartphone", UnitPrice = 1499.99m, StockQuantity = 15, Barcode = "AP002" },
                        new Product { Name = "iPhone 15 Pro 256GB", Category = "Smartphone", UnitPrice = 1099.99m, StockQuantity = 30, Barcode = "AP003" },
                        new Product { Name = "iPhone 15 256GB", Category = "Smartphone", UnitPrice = 999.99m, StockQuantity = 40, Barcode = "AP004" },
                        new Product { Name = "iPhone 15 128GB", Category = "Smartphone", UnitPrice = 899.99m, StockQuantity = 35, Barcode = "AP005" },
                        new Product { Name = "iPhone 14 128GB", Category = "Smartphone", UnitPrice = 749.99m, StockQuantity = 20, Barcode = "AP006" },
                        new Product { Name = "iPhone 14 Pro 256GB", Category = "Smartphone", UnitPrice = 849.99m, StockQuantity = 18, Barcode = "AP007" },
                        new Product { Name = "iPhone SE 3rd Gen 64GB", Category = "Smartphone", UnitPrice = 429.99m, StockQuantity = 22, Barcode = "AP008" },

                        // Smartphones - Samsung
                        new Product { Name = "Samsung Galaxy S24 Ultra 256GB", Category = "Smartphone", UnitPrice = 1299.99m, StockQuantity = 20, Barcode = "SS001" },
                        new Product { Name = "Samsung Galaxy S24 Ultra 512GB", Category = "Smartphone", UnitPrice = 1499.99m, StockQuantity = 12, Barcode = "SS002" },
                        new Product { Name = "Samsung Galaxy S24+ 256GB", Category = "Smartphone", UnitPrice = 999.99m, StockQuantity = 25, Barcode = "SS003" },
                        new Product { Name = "Samsung Galaxy S24 128GB", Category = "Smartphone", UnitPrice = 799.99m, StockQuantity = 30, Barcode = "SS004" },
                        new Product { Name = "Samsung Galaxy A55 128GB", Category = "Smartphone", UnitPrice = 449.99m, StockQuantity = 40, Barcode = "SS005" },
                        new Product { Name = "Samsung Galaxy A35 128GB", Category = "Smartphone", UnitPrice = 349.99m, StockQuantity = 45, Barcode = "SS006" },
                        new Product { Name = "Samsung Galaxy A15 128GB", Category = "Smartphone", UnitPrice = 199.99m, StockQuantity = 50, Barcode = "SS007" },
                        new Product { Name = "Samsung Galaxy Z Fold 5", Category = "Smartphone", UnitPrice = 1799.99m, StockQuantity = 10, Barcode = "SS008" },
                        new Product { Name = "Samsung Galaxy Z Flip 5", Category = "Smartphone", UnitPrice = 999.99m, StockQuantity = 15, Barcode = "SS009" },

                        // Smartphones - Google
                        new Product { Name = "Google Pixel 8 Pro 128GB", Category = "Smartphone", UnitPrice = 999.99m, StockQuantity = 18, Barcode = "GP001" },
                        new Product { Name = "Google Pixel 8 128GB", Category = "Smartphone", UnitPrice = 699.99m, StockQuantity = 22, Barcode = "GP002" },
                        new Product { Name = "Google Pixel 7a 128GB", Category = "Smartphone", UnitPrice = 499.99m, StockQuantity = 25, Barcode = "GP003" },

                        // Smartphones - Xiaomi
                        new Product { Name = "Xiaomi 14 Pro 256GB", Category = "Smartphone", UnitPrice = 899.99m, StockQuantity = 20, Barcode = "XI001" },
                        new Product { Name = "Xiaomi 14 256GB", Category = "Smartphone", UnitPrice = 699.99m, StockQuantity = 25, Barcode = "XI002" },
                        new Product { Name = "Xiaomi Redmi Note 13 Pro 256GB", Category = "Smartphone", UnitPrice = 349.99m, StockQuantity = 40, Barcode = "XI003" },
                        new Product { Name = "Xiaomi Redmi 13C 128GB", Category = "Smartphone", UnitPrice = 149.99m, StockQuantity = 55, Barcode = "XI004" },

                        // Smartphones - Other
                        new Product { Name = "OnePlus 12 256GB", Category = "Smartphone", UnitPrice = 799.99m, StockQuantity = 18, Barcode = "OP001" },
                        new Product { Name = "OnePlus 12R 128GB", Category = "Smartphone", UnitPrice = 499.99m, StockQuantity = 22, Barcode = "OP002" },
                        new Product { Name = "Sony Xperia 1 V 256GB", Category = "Smartphone", UnitPrice = 1199.99m, StockQuantity = 10, Barcode = "SN001" },
                        new Product { Name = "Huawei P60 Pro 256GB", Category = "Smartphone", UnitPrice = 899.99m, StockQuantity = 12, Barcode = "HW001" },

                        // Tablets
                        new Product { Name = "iPad Pro 12.9\" M2 256GB WiFi", Category = "Tablet", UnitPrice = 1099.99m, StockQuantity = 15, Barcode = "TB001" },
                        new Product { Name = "iPad Pro 11\" M2 256GB WiFi", Category = "Tablet", UnitPrice = 799.99m, StockQuantity = 18, Barcode = "TB002" },
                        new Product { Name = "iPad Air 5th Gen 256GB", Category = "Tablet", UnitPrice = 749.99m, StockQuantity = 20, Barcode = "TB003" },
                        new Product { Name = "iPad Mini 6th Gen 64GB", Category = "Tablet", UnitPrice = 499.99m, StockQuantity = 22, Barcode = "TB004" },
                        new Product { Name = "iPad 10th Gen 64GB", Category = "Tablet", UnitPrice = 449.99m, StockQuantity = 25, Barcode = "TB005" },
                        new Product { Name = "Samsung Galaxy Tab S9 Ultra", Category = "Tablet", UnitPrice = 1099.99m, StockQuantity = 12, Barcode = "TB006" },
                        new Product { Name = "Samsung Galaxy Tab S9+", Category = "Tablet", UnitPrice = 899.99m, StockQuantity = 15, Barcode = "TB007" },
                        new Product { Name = "Samsung Galaxy Tab S9", Category = "Tablet", UnitPrice = 699.99m, StockQuantity = 18, Barcode = "TB008" },
                        new Product { Name = "Samsung Galaxy Tab A9+", Category = "Tablet", UnitPrice = 299.99m, StockQuantity = 25, Barcode = "TB009" },

                        // Smartwatches
                        new Product { Name = "Apple Watch Series 9 45mm", Category = "Smartwatch", UnitPrice = 429.99m, StockQuantity = 30, Barcode = "SW001" },
                        new Product { Name = "Apple Watch Series 9 41mm", Category = "Smartwatch", UnitPrice = 399.99m, StockQuantity = 28, Barcode = "SW002" },
                        new Product { Name = "Apple Watch Ultra 2", Category = "Smartwatch", UnitPrice = 799.99m, StockQuantity = 12, Barcode = "SW003" },
                        new Product { Name = "Apple Watch SE 2nd Gen 44mm", Category = "Smartwatch", UnitPrice = 249.99m, StockQuantity = 35, Barcode = "SW004" },
                        new Product { Name = "Samsung Galaxy Watch 6 Classic 47mm", Category = "Smartwatch", UnitPrice = 399.99m, StockQuantity = 20, Barcode = "SW005" },
                        new Product { Name = "Samsung Galaxy Watch 6 44mm", Category = "Smartwatch", UnitPrice = 299.99m, StockQuantity = 25, Barcode = "SW006" },
                        new Product { Name = "Garmin Fenix 7 Pro", Category = "Smartwatch", UnitPrice = 699.99m, StockQuantity = 10, Barcode = "SW007" },

                        // Earphones & Headphones
                        new Product { Name = "AirPods Pro 2nd Gen", Category = "Audio", UnitPrice = 249.99m, StockQuantity = 50, Barcode = "AU001" },
                        new Product { Name = "AirPods 3rd Gen", Category = "Audio", UnitPrice = 169.99m, StockQuantity = 45, Barcode = "AU002" },
                        new Product { Name = "AirPods Max Silver", Category = "Audio", UnitPrice = 549.99m, StockQuantity = 15, Barcode = "AU003" },
                        new Product { Name = "Samsung Galaxy Buds2 Pro", Category = "Audio", UnitPrice = 179.99m, StockQuantity = 40, Barcode = "AU004" },
                        new Product { Name = "Samsung Galaxy Buds FE", Category = "Audio", UnitPrice = 99.99m, StockQuantity = 50, Barcode = "AU005" },
                        new Product { Name = "Sony WH-1000XM5", Category = "Audio", UnitPrice = 349.99m, StockQuantity = 20, Barcode = "AU006" },
                        new Product { Name = "Sony WF-1000XM5", Category = "Audio", UnitPrice = 279.99m, StockQuantity = 25, Barcode = "AU007" },
                        new Product { Name = "Bose QuietComfort 45", Category = "Audio", UnitPrice = 329.99m, StockQuantity = 18, Barcode = "AU008" },

                        // Chargers & Cables
                        new Product { Name = "Apple MagSafe Charger 15W", Category = "Charger", UnitPrice = 39.99m, StockQuantity = 80, Barcode = "CH001" },
                        new Product { Name = "Apple 20W USB-C Power Adapter", Category = "Charger", UnitPrice = 19.99m, StockQuantity = 100, Barcode = "CH002" },
                        new Product { Name = "Samsung 45W Super Fast Charger", Category = "Charger", UnitPrice = 49.99m, StockQuantity = 70, Barcode = "CH003" },
                        new Product { Name = "Anker 65W GaN Charger", Category = "Charger", UnitPrice = 35.99m, StockQuantity = 60, Barcode = "CH004" },
                        new Product { Name = "Anker PowerBank 20000mAh", Category = "Charger", UnitPrice = 59.99m, StockQuantity = 45, Barcode = "CH005" },
                        new Product { Name = "Baseus 100W USB-C Cable 2m", Category = "Charger", UnitPrice = 14.99m, StockQuantity = 120, Barcode = "CH006" },
                        new Product { Name = "Apple Lightning to USB-C Cable 1m", Category = "Charger", UnitPrice = 19.99m, StockQuantity = 90, Barcode = "CH007" },

                        // Cases
                        new Product { Name = "Apple iPhone 15 Pro Silicone Case", Category = "Case", UnitPrice = 49.99m, StockQuantity = 60, Barcode = "CS001" },
                        new Product { Name = "Apple iPhone 15 Clear Case", Category = "Case", UnitPrice = 49.99m, StockQuantity = 55, Barcode = "CS002" },
                        new Product { Name = "Spigen iPhone 15 Pro Tough Armor", Category = "Case", UnitPrice = 29.99m, StockQuantity = 70, Barcode = "CS003" },
                        new Product { Name = "Samsung S24 Ultra Leather Case", Category = "Case", UnitPrice = 39.99m, StockQuantity = 50, Barcode = "CS004" },
                        new Product { Name = "OtterBox Defender iPhone 15", Category = "Case", UnitPrice = 59.99m, StockQuantity = 40, Barcode = "CS005" },

                        // Screen Protectors
                        new Product { Name = "Belkin iPhone 15 Pro Screen Protector", Category = "Screen Protector", UnitPrice = 19.99m, StockQuantity = 100, Barcode = "SC001" },
                        new Product { Name = "Samsung S24 Ultra Screen Protector", Category = "Screen Protector", UnitPrice = 14.99m, StockQuantity = 90, Barcode = "SC002" },
                        new Product { Name = "Universal Tempered Glass 6.7\"", Category = "Screen Protector", UnitPrice = 9.99m, StockQuantity = 150, Barcode = "SC003" }
                    );
                    db.SaveChanges();
                }
            }

            Application.Run(new LoginForm());
        }
    }
}