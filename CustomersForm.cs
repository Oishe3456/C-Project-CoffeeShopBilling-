using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoffeeShopBilling.Models;
using CoffeeShopBilling.Services;

namespace CoffeeShopBilling.Forms
{
    public partial class CustomersForm : Form
    {
        private CustomerService customerService;

        public CustomersForm()
        {
            InitializeComponent();
            customerService = new CustomerService();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = customerService.GetAllCustomers();
                dgvCustomers.DataSource = customers;

                if (dgvCustomers.Columns["CustomerID"] != null)
                    dgvCustomers.Columns["CustomerID"].Visible = false;

                if (dgvCustomers.Columns["JoinDate"] != null)
                {
                    dgvCustomers.Columns["JoinDate"].HeaderText = "Join Date";
                    dgvCustomers.Columns["JoinDate"].DefaultCellStyle.Format = "MM/dd/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Customer newCustomer = new Customer
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = string.IsNullOrWhiteSpace(txtLastName.Text) ? null : txtLastName.Text.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? null : txtPhoneNumber.Text.Trim()
                };

                if (customerService.AddCustomer(newCustomer))
                {
                    MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadCustomers();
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhoneNumber.Clear();
            txtFirstName.Focus();
        }
    }
}