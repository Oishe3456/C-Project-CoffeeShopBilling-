using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CoffeeShopBilling.Forms
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // === Labels ===
            this.lblTitle = new Label();
            this.lblTotalCustomers = new Label();
            this.lblTotalProducts = new Label();
            this.lblTotalOrders = new Label();
            this.lblTotalRevenue = new Label();

            // === Navigation Buttons ===
            this.btnBilling = new Button();
            this.btnProducts = new Button();
            this.btnCustomers = new Button();
            this.btnCategories = new Button();
            this.btnLogout = new Button();

            // === Chart ===
            this.chartTopProducts = new Chart();
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series series1 = new Series();

            this.SuspendLayout();

            // === Form Settings ===
            this.Text = "Admin Dashboard";
            this.ClientSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.MaximizeBox = false;

            // === Title Label ===
            this.lblTitle.Text = "☕ Coffee Shop Admin Dashboard";
            this.lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.SaddleBrown;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(20, 20);

            // === Stats Labels ===
            this.lblTotalCustomers.Text = "Loading...";
            this.lblTotalCustomers.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblTotalCustomers.ForeColor = Color.DarkBlue;
            this.lblTotalCustomers.AutoSize = true;
            this.lblTotalCustomers.Location = new Point(20, 80);

            this.lblTotalProducts.Text = "Loading...";
            this.lblTotalProducts.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblTotalProducts.ForeColor = Color.DarkBlue;
            this.lblTotalProducts.AutoSize = true;
            this.lblTotalProducts.Location = new Point(220, 80);

            this.lblTotalOrders.Text = "Loading...";
            this.lblTotalOrders.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblTotalOrders.ForeColor = Color.DarkBlue;
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Location = new Point(420, 80);

            this.lblTotalRevenue.Text = "Loading...";
            this.lblTotalRevenue.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = Color.DarkBlue;
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new Point(620, 80);

            // === Navigation Buttons ===
            // Billing
            this.btnBilling.Text = "🧾 Billing System";
            this.btnBilling.Size = new Size(180, 60);
            this.btnBilling.Location = new Point(50, 150);
            this.btnBilling.BackColor = Color.SaddleBrown;
            this.btnBilling.ForeColor = Color.White;
            this.btnBilling.FlatStyle = FlatStyle.Flat;
            this.btnBilling.FlatAppearance.BorderSize = 0;
            this.btnBilling.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);

            // Products
            this.btnProducts.Text = "📦 Manage Products";
            this.btnProducts.Size = new Size(180, 60);
            this.btnProducts.Location = new Point(260, 150);
            this.btnProducts.BackColor = Color.SaddleBrown;
            this.btnProducts.ForeColor = Color.White;
            this.btnProducts.FlatStyle = FlatStyle.Flat;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            // Customers
            this.btnCustomers.Text = "👥 Manage Customers";
            this.btnCustomers.Size = new Size(180, 60);
            this.btnCustomers.Location = new Point(50, 240);
            this.btnCustomers.BackColor = Color.SaddleBrown;
            this.btnCustomers.ForeColor = Color.White;
            this.btnCustomers.FlatStyle = FlatStyle.Flat;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // Categories
            this.btnCategories.Text = "📂 Manage Categories";
            this.btnCategories.Size = new Size(180, 60);
            this.btnCategories.Location = new Point(260, 240);
            this.btnCategories.BackColor = Color.SaddleBrown;
            this.btnCategories.ForeColor = Color.White;
            this.btnCategories.FlatStyle = FlatStyle.Flat;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);

            // Logout
            this.btnLogout.Text = "🚪 Logout";
            this.btnLogout.Size = new Size(100, 35);
            this.btnLogout.Location = new Point(780, 520);
            this.btnLogout.BackColor = Color.DarkRed;
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // === Chart ===
            this.chartTopProducts.Location = new Point(470, 150);
            this.chartTopProducts.Size = new Size(400, 350);
            this.chartTopProducts.BackColor = Color.White;
            chartArea1.Name = "ChartArea1";
            this.chartTopProducts.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTopProducts.Legends.Add(legend1);
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "TopProducts";
            this.chartTopProducts.Series.Add(series1);

            // === Add Controls ===
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTotalCustomers);
            this.Controls.Add(this.lblTotalProducts);
            this.Controls.Add(this.lblTotalOrders);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.btnBilling);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.chartTopProducts);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // === Fields ===
        private Label lblTitle;
        private Label lblTotalCustomers;
        private Label lblTotalProducts;
        private Label lblTotalOrders;
        private Label lblTotalRevenue;

        private Button btnBilling;
        private Button btnProducts;
        private Button btnCustomers;
        private Button btnCategories;
        private Button btnLogout;

        private Chart chartTopProducts;
    }
}
