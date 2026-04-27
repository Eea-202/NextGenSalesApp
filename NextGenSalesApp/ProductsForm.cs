using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var product = new Product
                {
                    Name = txtName.Text,
                    Category = txtCategory.Text,
                    UnitPrice = decimal.Parse(txtPrice.Text),
                    StockQuantity = int.Parse(txtStock.Text),
                    Barcode = txtBarcode.Text
                };
                db.Products.Add(product);
                db.SaveChanges();
                LoadProducts();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                using (var db = new AppDbContext())
                {
                    var product = db.Products.Find(id);
                    if (product != null)
                    {
                        product.Name = txtName.Text;
                        product.Category = txtCategory.Text;
                        product.UnitPrice = decimal.Parse(txtPrice.Text);
                        product.StockQuantity = int.Parse(txtStock.Text);
                        product.Barcode = txtBarcode.Text;
                        db.SaveChanges();
                        LoadProducts();
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
                using (var db = new AppDbContext())
                {
                    var product = db.Products.Find(id);
                    if (product != null)
                    {
                        db.Products.Remove(product);
                        db.SaveChanges();
                        LoadProducts();
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtCategory.Text = row.Cells["Category"].Value?.ToString();
                txtPrice.Text = row.Cells["UnitPrice"].Value?.ToString();
                txtStock.Text = row.Cells["StockQuantity"].Value?.ToString();
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            }
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {

        }
    }
}