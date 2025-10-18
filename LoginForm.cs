using System;
using System.Windows.Forms;
using CoffeeShopBilling.Services;
using CoffeeShopBilling.Models;

namespace CoffeeShopBilling.Forms
{
    public partial class LoginForm : Form
    {
        private AuthService authService;
        private bool passwordVisible = false;

        public LoginForm()
        {
            InitializeComponent();
            authService = new AuthService();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Please enter both username and password.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                User user = authService.ValidateUser(txtUsername.Text, txtPassword.Text);
                if (user != null)
                {
                    CurrentUser.User = user;

                    this.Hide();

                    if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        AdminDashboardForm adminForm = new AdminDashboardForm();
                        adminForm.ShowDialog();
                    }
                    else if (user.Role.Equals("Cashier", StringComparison.OrdinalIgnoreCase))
                    {
                        BillingForm billingForm = new BillingForm(user);
                        billingForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Unknown role. Cannot proceed.", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void picShowPassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;
            txtPassword.PasswordChar = passwordVisible ? '\0' : '*';
            picShowPassword.Image = passwordVisible
                ? Properties.Resources.eye_open
                : Properties.Resources.eye_closed;
        }
    }



    public static class CurrentUser
    {
        public static User User { get; set; }
    }
}