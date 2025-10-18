using System;
using System.Windows.Forms;
using CoffeeShopBilling.Models;
using CoffeeShopBilling.Services;

namespace CoffeeShopBilling.Forms
{
    public partial class AddCustomerForm : Form
    {
        private CustomerService customerService;
        public Customer Customer { get; private set; }

        public AddCustomerForm(string phoneNumber = "")
        {
            InitializeComponent();
            customerService = new CustomerService();
            txtPhoneNumber.Text = phoneNumber;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFirstName.Focus();
                    return;
                }

                Customer = new Customer
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = string.IsNullOrWhiteSpace(txtLastName.Text) ? null : txtLastName.Text.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? null : txtPhoneNumber.Text.Trim()
                };

                if (customerService.AddCustomer(Customer))
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}