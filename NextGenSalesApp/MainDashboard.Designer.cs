namespace NextGenSalesApp
{
    partial class MainDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnProducts = new Button();
            btnNewSale = new Button();
            btnInventoryReport = new Button();
            label1 = new Label();
            btnSalesHistory = new Button();
            btnLowStock = new Button();
            btnUserManagement = new Button();
            SuspendLayout();
            // 
            // btnProducts
            // 
            btnProducts.BackColor = Color.RoyalBlue;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnProducts.ForeColor = Color.White;
            btnProducts.Location = new Point(51, 150);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(180, 60);
            btnProducts.TabIndex = 0;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnNewSale
            // 
            btnNewSale.BackColor = Color.RoyalBlue;
            btnNewSale.FlatStyle = FlatStyle.Flat;
            btnNewSale.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnNewSale.ForeColor = Color.White;
            btnNewSale.Location = new Point(307, 150);
            btnNewSale.Name = "btnNewSale";
            btnNewSale.Size = new Size(180, 60);
            btnNewSale.TabIndex = 1;
            btnNewSale.Text = "New Sale";
            btnNewSale.UseVisualStyleBackColor = false;
            btnNewSale.Click += btnNewSale_Click;
            // 
            // btnInventoryReport
            // 
            btnInventoryReport.BackColor = Color.RoyalBlue;
            btnInventoryReport.FlatStyle = FlatStyle.Flat;
            btnInventoryReport.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnInventoryReport.ForeColor = Color.White;
            btnInventoryReport.Location = new Point(557, 150);
            btnInventoryReport.Name = "btnInventoryReport";
            btnInventoryReport.Size = new Size(180, 60);
            btnInventoryReport.TabIndex = 2;
            btnInventoryReport.Text = "Inventory Report";
            btnInventoryReport.UseVisualStyleBackColor = false;
            btnInventoryReport.Click += btnInventoryReport_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(205, 57);
            label1.Name = "label1";
            label1.Size = new Size(353, 24);
            label1.TabIndex = 3;
            label1.Text = "Welcome to NextGen Mobile Store";
            // 
            // btnSalesHistory
            // 
            btnSalesHistory.BackColor = Color.RoyalBlue;
            btnSalesHistory.FlatStyle = FlatStyle.Flat;
            btnSalesHistory.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSalesHistory.ForeColor = Color.White;
            btnSalesHistory.Location = new Point(51, 299);
            btnSalesHistory.Name = "btnSalesHistory";
            btnSalesHistory.Size = new Size(180, 60);
            btnSalesHistory.TabIndex = 4;
            btnSalesHistory.Text = "Sales History";
            btnSalesHistory.UseVisualStyleBackColor = false;
            btnSalesHistory.Click += btnSalesHistory_Click;
            // 
            // btnLowStock
            // 
            btnLowStock.BackColor = Color.RoyalBlue;
            btnLowStock.FlatStyle = FlatStyle.Flat;
            btnLowStock.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnLowStock.ForeColor = Color.White;
            btnLowStock.Location = new Point(307, 299);
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Size = new Size(180, 60);
            btnLowStock.TabIndex = 5;
            btnLowStock.Text = "Low Stock Alert";
            btnLowStock.UseVisualStyleBackColor = false;
            btnLowStock.Click += btnLowStock_Click;
            // 
            // btnUserManagement
            // 
            btnUserManagement.BackColor = Color.RoyalBlue;
            btnUserManagement.FlatStyle = FlatStyle.Flat;
            btnUserManagement.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUserManagement.ForeColor = Color.White;
            btnUserManagement.Location = new Point(557, 299);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.Size = new Size(180, 60);
            btnUserManagement.TabIndex = 6;
            btnUserManagement.Text = "User Management";
            btnUserManagement.UseVisualStyleBackColor = false;
            btnUserManagement.Click += btnUserManagement_Click;
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(784, 461);
            Controls.Add(btnUserManagement);
            Controls.Add(btnLowStock);
            Controls.Add(btnSalesHistory);
            Controls.Add(label1);
            Controls.Add(btnInventoryReport);
            Controls.Add(btnNewSale);
            Controls.Add(btnProducts);
            Name = "MainDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NextGen Mobile Store - Dashboard";
            Load += MainDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProducts;
        private Button btnNewSale;
        private Button btnInventoryReport;
        private Label label1;
        private Button btnSalesHistory;
        private Button btnLowStock;
        private Button btnUserManagement;
    }
}