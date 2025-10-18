using System;
using System.Windows.Forms;

namespace CoffeeShopBilling.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Text = $"Coffee Shop System - Welcome {CurrentUser.User.Username} ({CurrentUser.User.Role})";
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
            //CustomersForm customersForm = new CustomersForm();
            //customersForm.ShowDialog();
            MessageBox.Show("Customers");
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            CategoriesForm categoriesForm = new CategoriesForm();
            categoriesForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.User = null;
            this.Close();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}