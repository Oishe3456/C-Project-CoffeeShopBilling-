using System.Windows.Forms;

namespace CoffeeShopBilling.Forms
{
    partial class MainForm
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
            this.btnBilling = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // === Form setup ===
            this.Text = "Coffee Shop - Main Menu";
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.Bisque;
            this.MaximizeBox = false;

            // === Welcome Label ===
            this.lblWelcome.Text = "☕ Coffee Shop Management System";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe Script", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.Maroon;
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(40, 25);

            // === Buttons ===
            System.Drawing.Size btnSize = new System.Drawing.Size(180, 60);

            // Billing Button
            this.btnBilling.Text = "🧾 Billing System";
            this.btnBilling.Size = btnSize;
            this.btnBilling.Location = new System.Drawing.Point(50, 100);
            this.btnBilling.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnBilling.ForeColor = System.Drawing.Color.White;
            this.btnBilling.FlatStyle = FlatStyle.Flat;
            this.btnBilling.FlatAppearance.BorderSize = 0;
            this.btnBilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);

            // Products Button
            this.btnProducts.Text = "📦 Manage Products";
            this.btnProducts.Size = btnSize;
            this.btnProducts.Location = new System.Drawing.Point(260, 100);
            this.btnProducts.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.FlatStyle = FlatStyle.Flat;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            // Customers Button
            this.btnCustomers.Text = "👥 Manage Customers";
            this.btnCustomers.Size = btnSize;
            this.btnCustomers.Location = new System.Drawing.Point(50, 180);
            this.btnCustomers.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.FlatStyle = FlatStyle.Flat;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // Categories Button
            this.btnCategories.Text = "📂 Manage Categories";
            this.btnCategories.Size = btnSize;
            this.btnCategories.Location = new System.Drawing.Point(260, 180);
            this.btnCategories.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.FlatStyle = FlatStyle.Flat;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);

            // Logout Button
            this.btnLogout.Text = "🚪 Logout";
            this.btnLogout.Size = new System.Drawing.Size(100, 35);
            this.btnLogout.Location = new System.Drawing.Point(370, 320);
            this.btnLogout.BackColor = System.Drawing.Color.DarkRed;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // === Add controls ===
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnBilling);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.btnLogout);

            this.ResumeLayout(false);
            this.PerformLayout();
        }


        #endregion
        private System.Windows.Forms.Button btnBilling;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
    }
}