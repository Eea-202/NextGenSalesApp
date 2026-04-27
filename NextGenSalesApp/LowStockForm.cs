using NextGenSalesApp.Data;

namespace NextGenSalesApp
{
    public partial class LowStockForm : Form
    {
        public LowStockForm()
        {
            InitializeComponent();
            LoadLowStock();
        }

        private void LowStockForm_Load(object sender, EventArgs e)
        {

        }

        private void LoadLowStock()
        {
            using (var db = new AppDbContext())
            {
                var lowStock = db.Products
                    .Where(p => p.StockQuantity <= 20)
                    .OrderBy(p => p.StockQuantity)
                    .Select(p => new
                    {
                        p.Name,
                        p.Category,
                        p.StockQuantity,
                        p.UnitPrice,
                        p.Barcode
                    })
                    .ToList();

                dataGridView1.DataSource = lowStock;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}