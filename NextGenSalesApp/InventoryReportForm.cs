using NextGenSalesApp.Data;

namespace NextGenSalesApp
{
    public partial class InventoryReportForm : Form
    {
        public InventoryReportForm()
        {
            InitializeComponent();
            LoadReport();
        }

        private void LoadReport()
        {
            using (var db = new AppDbContext())
            {
                var report = db.Products
                    .Where(p => p.StockQuantity >= 0)
                    .OrderBy(p => p.Category)
                    .Select(p => new
                    {
                        p.Name,
                        p.Category,
                        p.UnitPrice,
                        p.StockQuantity,
                        p.Barcode
                    })
                    .ToList();

                dataGridView1.DataSource = report;
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void InventoryReportForm_Load(object sender, EventArgs e)
        {

        }
    }
}