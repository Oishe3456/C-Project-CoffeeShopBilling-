using System.Drawing;
using System.Windows.Forms;

namespace CoffeeShopBilling.Forms
{
    partial class CustomersForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvCustomers = new DataGridView();
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            this.txtPhoneNumber = new TextBox();
            this.btnAdd = new Button();
            this.btnRefresh = new Button();
            this.lblFirstName = new Label();
            this.lblLastName = new Label();
            this.lblPhoneNumber = new Label();
            this.lblTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.SuspendLayout();

            // === Form setup ===
            this.Text = "Coffee Shop - Manage Customers";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Bisque;

            // === Title ===
            this.lblTitle.Text = "☕ Customer Management";
            this.lblTitle.Font = new Font("Segoe Script", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.Maroon;
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(400, 40);

            // === First Name ===
            this.lblFirstName.Text = "First Name:";
            this.lblFirstName.Location = new Point(20, 80);
            this.lblFirstName.Size = new Size(100, 25);
            this.lblFirstName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblFirstName.ForeColor = Color.SaddleBrown;

            this.txtFirstName.Location = new Point(130, 78);
            this.txtFirstName.Size = new Size(150, 22);

            // === Last Name ===
            this.lblLastName.Text = "Last Name:";
            this.lblLastName.Location = new Point(300, 80);
            this.lblLastName.Size = new Size(100, 25);
            this.lblLastName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblLastName.ForeColor = Color.SaddleBrown;

            this.txtLastName.Location = new Point(400, 78);
            this.txtLastName.Size = new Size(150, 22);

            // === Phone Number ===
            this.lblPhoneNumber.Text = "Phone:";
            this.lblPhoneNumber.Location = new Point(20, 120);
            this.lblPhoneNumber.Size = new Size(100, 25);
            this.lblPhoneNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPhoneNumber.ForeColor = Color.SaddleBrown;

            this.txtPhoneNumber.Location = new Point(130, 118);
            this.txtPhoneNumber.Size = new Size(150, 22);

            // === Buttons ===
            this.btnAdd.Text = "➕ Add Customer";
            this.btnAdd.Location = new Point(300, 115);
            this.btnAdd.Size = new Size(140, 35);
            this.btnAdd.BackColor = Color.SaddleBrown;
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAdd.Click += btnAdd_Click;

            this.btnRefresh.Text = "🔄 Refresh";
            this.btnRefresh.Location = new Point(450, 115);
            this.btnRefresh.Size = new Size(100, 35);
            this.btnRefresh.BackColor = Color.DarkOrange;
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRefresh.Click += btnRefresh_Click;

            // === DataGridView ===
            this.dgvCustomers.Location = new Point(20, 170);
            this.dgvCustomers.Size = new Size(750, 380);
            this.dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.BackgroundColor = Color.Linen;
            this.dgvCustomers.GridColor = Color.SaddleBrown;
            this.dgvCustomers.DefaultCellStyle.BackColor = Color.WhiteSmoke;
            this.dgvCustomers.DefaultCellStyle.ForeColor = Color.Black;
            this.dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.Peru;
            this.dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.White;

            // === Add controls ===
            this.Controls.AddRange(new Control[] {
                lblTitle, lblFirstName, txtFirstName, lblLastName, txtLastName,
                lblPhoneNumber, txtPhoneNumber, btnAdd, btnRefresh, dgvCustomers
            });

            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhoneNumber;
        private Button btnAdd;
        private Button btnRefresh;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblPhoneNumber;
        private Label lblTitle;
    }
}
