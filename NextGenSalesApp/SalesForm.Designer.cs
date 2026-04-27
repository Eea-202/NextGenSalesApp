namespace NextGenSalesApp
{
    partial class SalesForm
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
            dataGridView1 = new DataGridView();
            txtSearch = new TextBox();
            txtQuantity = new TextBox();
            lblTotal = new Label();
            btnAddToCart = new Button();
            btnCompleteSale = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.MidnightBlue;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(807, 548);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(944, 121);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 1;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(944, 215);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(200, 23);
            txtQuantity.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(944, 287);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 18);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total: 0";
            // 
            // btnAddToCart
            // 
            btnAddToCart.BackColor = Color.RoyalBlue;
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(825, 347);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(114, 23);
            btnAddToCart.TabIndex = 4;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = false;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // btnCompleteSale
            // 
            btnCompleteSale.BackColor = Color.RoyalBlue;
            btnCompleteSale.FlatStyle = FlatStyle.Flat;
            btnCompleteSale.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCompleteSale.ForeColor = Color.White;
            btnCompleteSale.Location = new Point(1017, 347);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Size = new Size(127, 23);
            btnCompleteSale.TabIndex = 5;
            btnCompleteSale.Text = "Complete Sale";
            btnCompleteSale.UseVisualStyleBackColor = false;
            btnCompleteSale.Click += btnCompleteSale_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(825, 124);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 6;
            label1.Text = "Search Product:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(825, 218);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 7;
            label2.Text = "Quantity:";
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1168, 572);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCompleteSale);
            Controls.Add(btnAddToCart);
            Controls.Add(lblTotal);
            Controls.Add(txtQuantity);
            Controls.Add(txtSearch);
            Controls.Add(dataGridView1);
            Name = "SalesForm";
            Text = "NextGen Mobile Store - Sales";
            Load += SalesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtSearch;
        private TextBox txtQuantity;
        private Label lblTotal;
        private Button btnAddToCart;
        private Button btnCompleteSale;
        private Label label1;
        private Label label2;
    }
}