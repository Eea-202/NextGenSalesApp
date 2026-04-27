using NextGenSalesApp.Data;
using NextGenSalesApp.Models;

namespace NextGenSalesApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == textBox1.Text && u.PasswordHash == textBox2.Text);

                if (user != null)
                {
                    CurrentUser.Username = user.Username;
                    CurrentUser.Role = user.Role;
                    CurrentUser.UserId = user.UserId;
                    MainDashboard dashboard = new MainDashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e) { }
    }
}