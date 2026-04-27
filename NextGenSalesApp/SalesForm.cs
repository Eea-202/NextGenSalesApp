using NextGenSalesApp.Business;
using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp
{
    public partial class SalesForm : Form
    {
        private List<CartItem> cart = new List<CartItem>();
        private SaleManager saleManager = new SaleManager();

        public SalesForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (var db = new AppDbContext())
            {
                dataGridView1.DataSource = db.Products.ToList();
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var product = db.Products
                    .Where(p => p.Name.Contains(txtSearch.Text))
                    .FirstOrDefault();

                if (product == null) { MessageBox.Show("Product not found!"); return; }

                int qty = int.Parse(txtQuantity.Text);

                if (!saleManager.ValidateStock(product.Id, qty)) { MessageBox.Show("Not enough stock!"); return; }

                var existing = cart.FirstOrDefault(c => c.ProductId == product.Id);
                if (existing != null)
                    existing.Quantity += qty;
                else
                    cart.Add(new CartItem { ProductId = product.Id, ProductName = product.Name, UnitPrice = product.UnitPrice, Quantity = qty });

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = cart;
                lblTotal.Text = "Total: $" + saleManager.CalculateTotal(cart).ToString("F2");
            }
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0) { MessageBox.Show("Cart is empty!"); return; }
            saleManager.CompleteSale(cart, CurrentUser.UserId);
            MessageBox.Show("Sale completed successfully!");
            cart.Clear();
            dataGridView1.DataSource = null;
            lblTotal.Text = "Total: $0.00";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtSearch.Text = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value?.ToString();
            }
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {

        }
    }
}