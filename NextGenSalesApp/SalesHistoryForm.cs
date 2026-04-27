using NextGenSalesApp.Data;

namespace NextGenSalesApp
{
    public partial class SalesHistoryForm : Form
    {
        public SalesHistoryForm()
        {
            InitializeComponent();
            LoadSalesHistory();
        }

        private void LoadSalesHistory()
        {
            using (var db = new AppDbContext())
            {
                var sales = db.SaleDetails
                    .OrderByDescending(s => s.SaleId)
                    .Select(s => new
                    {
                        s.SaleId,
                        s.ProductName,
                        s.Quantity,
                        s.UnitPrice,
                        Total = s.Quantity * s.UnitPrice,
                        Date = db.Sales.Where(sa => sa.SaleId == s.SaleId).Select(sa => sa.TransactionDate).FirstOrDefault(),
                        Staff = db.Users.Where(u => u.UserId == db.Sales.Where(sa => sa.SaleId == s.SaleId).Select(sa => sa.UserId).FirstOrDefault()).Select(u => u.Username).FirstOrDefault()
                    })
                    .ToList();

                dataGridView1.DataSource = sales;
            }
        }

        private void SalesHistoryForm_Load(object sender, EventArgs e) { }
    }
}