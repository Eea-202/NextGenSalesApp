using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp
{
    public partial class UserManagementForm : Form
    {
        public UserManagementForm()
        {
            InitializeComponent();
            cmbRole.Items.AddRange(new string[] { "Admin", "Staff" });
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var db = new AppDbContext())
            {
                dataGridView1.DataSource = db.Users.ToList();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtUserName.Text = dataGridView1.Rows[e.RowIndex].Cells["Username"].Value?.ToString();
                txtPassword.Text = dataGridView1.Rows[e.RowIndex].Cells["PasswordHash"].Value?.ToString();
                cmbRole.Text = dataGridView1.Rows[e.RowIndex].Cells["Role"].Value?.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                db.Users.Add(new AppUser
                {
                    Username = txtUserName.Text,
                    PasswordHash = txtPassword.Text,
                    Role = cmbRole.Text
                });
                db.SaveChanges();
                LoadUsers();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = (int)dataGridView1.SelectedRows[0].Cells["UserId"].Value;
                using (var db = new AppDbContext())
                {
                    var user = db.Users.Find(id);
                    if (user != null)
                    {
                        user.Username = txtUserName.Text;
                        user.PasswordHash = txtPassword.Text;
                        user.Role = cmbRole.Text;
                        db.SaveChanges();
                        LoadUsers();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = (int)dataGridView1.SelectedRows[0].Cells["UserId"].Value;
                using (var db = new AppDbContext())
                {
                    var user = db.Users.Find(id);
                    if (user != null)
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                        LoadUsers();
                    }
                }
            }
        }

        private void UserManagementForm_Load(object sender, EventArgs e) { }
    }
}