using NextGenSalesApp.Models;

namespace NextGenSalesApp

{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductsForm productsForm = new ProductsForm();
            productsForm.Show();
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            SalesForm salesForm = new SalesForm();
            salesForm.Show();
        }

        private void btnInventoryReport_Click(object sender, EventArgs e)
        {
            InventoryReportForm reportForm = new InventoryReportForm();
            reportForm.Show();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            SalesHistoryForm salesHistory = new SalesHistoryForm();
            salesHistory.Show();
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            LowStockForm lowStock = new LowStockForm();
            lowStock.Show();
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "Admin")
            {
                MessageBox.Show("Access denied! Only admins can manage users.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UserManagementForm userManagement = new UserManagementForm();
            userManagement.Show();
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}