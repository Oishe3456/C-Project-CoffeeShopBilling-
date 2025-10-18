using CoffeeShopBilling.Models;
using CoffeeShopBilling.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CoffeeShopBilling.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private AdminService adminService;

        public AdminDashboardForm()
        {
            InitializeComponent();
            adminService = new AdminService();
            LoadStats();
        }

        private void LoadStats()
        {
            lblTotalCustomers.Text = $"Total Customers: {adminService.GetTotalCustomers()}";
            lblTotalProducts.Text = $"Total Products: {adminService.GetTotalProducts()}";
            lblTotalOrders.Text = $"Total Orders: {adminService.GetTotalOrders()}";
            lblTotalRevenue.Text = $"Total Revenue: {adminService.GetTotalRevenue():C}";

            chartTopProducts.Series["TopProducts"].Points.Clear();

            var allItems = adminService.GetAllOrderItems();
            var topProducts = allItems
                .GroupBy(i => i.ProductName)
                .Select(g => new { ProductName = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .Take(10);

            foreach (var p in topProducts)
            {
                chartTopProducts.Series["TopProducts"].Points.AddXY(p.ProductName, p.Quantity);
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            BillingForm billingForm = new BillingForm(CurrentUser.User);
            billingForm.ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductsForm productsForm = new ProductsForm();
            productsForm.ShowDialog();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomersForm customersForm = new CustomersForm();
            customersForm.ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            CategoriesForm categoriesForm = new CategoriesForm();
            categoriesForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.User = null;
            this.Hide();

            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();

            this.Close();
        }

    }
}
