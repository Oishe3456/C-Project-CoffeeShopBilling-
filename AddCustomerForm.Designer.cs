using System.Windows.Forms;

namespace CoffeeShopBilling.Forms
{
    partial class AddCustomerForm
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
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            this.txtPhoneNumber = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblFirstName = new Label();
            this.lblLastName = new Label();
            this.lblPhoneNumber = new Label();
            this.lblTitle = new Label();
            this.SuspendLayout();

            // === Form setup ===
            this.ClientSize = new System.Drawing.Size(400, 280);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Coffee Shop - Add Customer";
            this.BackColor = System.Drawing.Color.Bisque;

            // === Title ===
            this.lblTitle.Font = new System.Drawing.Font("Segoe Script", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblTitle.Location = new System.Drawing.Point(50, 20);
            this.lblTitle.Size = new System.Drawing.Size(300, 35);
            this.lblTitle.Text = "☕ Add New Customer";

            // === First Name ===
            this.lblFirstName.Text = "First Name:";
            this.lblFirstName.Location = new System.Drawing.Point(30, 80);
            this.lblFirstName.Size = new System.Drawing.Size(90, 25);
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.Color.SaddleBrown;

            this.txtFirstName.Location = new System.Drawing.Point(130, 80);
            this.txtFirstName.Size = new System.Drawing.Size(220, 22);

            // === Last Name ===
            this.lblLastName.Text = "Last Name:";
            this.lblLastName.Location = new System.Drawing.Point(30, 120);
            this.lblLastName.Size = new System.Drawing.Size(90, 25);
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.Color.SaddleBrown;

            this.txtLastName.Location = new System.Drawing.Point(130, 120);
            this.txtLastName.Size = new System.Drawing.Size(220, 22);

            // === Phone Number ===
            this.lblPhoneNumber.Text = "Phone:";
            this.lblPhoneNumber.Location = new System.Drawing.Point(30, 160);
            this.lblPhoneNumber.Size = new System.Drawing.Size(90, 25);
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.SaddleBrown;

            this.txtPhoneNumber.Location = new System.Drawing.Point(130, 160);
            this.txtPhoneNumber.Size = new System.Drawing.Size(220, 22);

            // === Save Button ===
            this.btnSave.Text = "💾 Save";
            this.btnSave.Location = new System.Drawing.Point(130, 210);
            this.btnSave.Size = new System.Drawing.Size(90, 35);
            this.btnSave.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // === Cancel Button ===
            this.btnCancel.Text = "✖ Cancel";
            this.btnCancel.Location = new System.Drawing.Point(230, 210);
            this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // === Add controls ===
            this.Controls.AddRange(new Control[] {
                lblTitle, lblFirstName, txtFirstName,
                lblLastName, txtLastName, lblPhoneNumber, txtPhoneNumber,
                btnSave, btnCancel
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }


        #endregion
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private TextBox txtPhoneNumber;
        private Button btnSave;
        private Button btnCancel;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblPhoneNumber;
        private Label lblTitle;
    }
}