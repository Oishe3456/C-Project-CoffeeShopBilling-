using System.Windows.Forms;

namespace CoffeeShopBilling.Forms
{
    partial class CategoriesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;
        private Button btnSearch;
        private DataGridView dgvCategories;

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
            this.dgvCategories = new DataGridView();
            this.txtCategoryName = new TextBox();
            this.lblCategoryName = new Label();
            this.lblTitle = new Label();
            this.btnAdd = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnRefresh = new Button();
            this.btnSearch = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.SuspendLayout();

            // === Form setup ===
            this.Text = "Coffee Shop - Manage Categories";
            this.Size = new System.Drawing.Size(650, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.Bisque;

            // === Title ===
            this.lblTitle.Text = "☕ Category Management";
            this.lblTitle.Font = new System.Drawing.Font("Segoe Script", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Size = new System.Drawing.Size(400, 35);

            // === Category Name Label ===
            this.lblCategoryName.Text = "Category Name:";
            this.lblCategoryName.Location = new System.Drawing.Point(20, 80);
            this.lblCategoryName.Size = new System.Drawing.Size(120, 25);
            this.lblCategoryName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategoryName.ForeColor = System.Drawing.Color.SaddleBrown;

            // === Category Name TextBox ===
            this.txtCategoryName.Location = new System.Drawing.Point(150, 80);
            this.txtCategoryName.Size = new System.Drawing.Size(220, 22);

            // === Add/Update Button ===
            this.btnAdd.Text = "➕ Add";
            this.btnAdd.Location = new System.Drawing.Point(390, 75);
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // === Delete Button ===
            this.btnDelete.Text = "🗑 Delete";
            this.btnDelete.Location = new System.Drawing.Point(500, 75);
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // === Clear Button ===
            this.btnClear.Text = "🧹 Clear";
            this.btnClear.Location = new System.Drawing.Point(390, 120);
            this.btnClear.Size = new System.Drawing.Size(100, 35);
            this.btnClear.BackColor = System.Drawing.Color.DarkOrange;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // === Refresh Button ===
            this.btnRefresh.Text = "🔄 Refresh";
            this.btnRefresh.Location = new System.Drawing.Point(500, 120);
            this.btnRefresh.Size = new System.Drawing.Size(100, 35);
            this.btnRefresh.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // === Search Button ===
            this.btnSearch.Text = "🔍 Search";
            this.btnSearch.Location = new System.Drawing.Point(150, 110);
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // === DataGridView ===
            this.dgvCategories.Location = new System.Drawing.Point(20, 160);
            this.dgvCategories.Size = new System.Drawing.Size(600, 340);
            this.dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.Linen;
            this.dgvCategories.GridColor = System.Drawing.Color.SaddleBrown;
            this.dgvCategories.DefaultCellStyle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvCategories.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvCategories.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Peru;
            this.dgvCategories.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCategories.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvCategories_CellDoubleClick);

            // === Add controls ===
            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblCategoryName, txtCategoryName,
                btnAdd, btnDelete, btnClear, btnRefresh, btnSearch,
                dgvCategories
            });

            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
