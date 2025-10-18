using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CoffeeShopBilling.Models;
using CoffeeShopBilling.Services;

namespace CoffeeShopBilling.Forms
{
    public partial class CategoriesForm : Form
    {
        private CategoryService categoryService;
        private Category selectedCategory = null;

        public CategoriesForm()
        {
            InitializeComponent();
            categoryService = new CategoryService();
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                var categories = categoryService.GetAllCategories();
                dgvCategories.DataSource = categories;

                if (dgvCategories.Columns["CategoryID"] != null)
                    dgvCategories.Columns["CategoryID"].Visible = false;

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                {
                    MessageBox.Show("Category name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = txtCategoryName.Text.Trim();

                if (selectedCategory == null)
                {
                    Category newCategory = new Category { CategoryName = name };
                    if (categoryService.AddCategory(name))
                    {
                        MessageBox.Show("Category added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCategories();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    selectedCategory.CategoryName = name;
                    if (categoryService.UpdateCategory(selectedCategory))
                    {
                        MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCategories();
                        selectedCategory = null;
                        btnAdd.Text = "➕ Add";
                    }
                    else
                    {
                        MessageBox.Show("Failed to update category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int categoryId = (int)dgvCategories.Rows[e.RowIndex].Cells["CategoryID"].Value;
                selectedCategory = categoryService.GetCategoryById(categoryId);

                if (selectedCategory != null)
                {
                    txtCategoryName.Text = selectedCategory.CategoryName;
                    btnAdd.Text = "💾 Update";
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryId = (int)dgvCategories.SelectedRows[0].Cells["CategoryID"].Value;
            var category = categoryService.GetCategoryById(categoryId);
            if (category == null) return;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete '{category.CategoryName}'?",
                                                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (categoryService.DeleteCategory(categoryId))
                {
                    MessageBox.Show("Category deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategories();
                }
                else
                {
                    MessageBox.Show("Delete failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtCategoryName.Clear();
            selectedCategory = null;
            btnAdd.Text = "➕ Add";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtCategoryName.Text.Trim().ToLower();
            var filtered = categoryService.GetAllCategories()
                            .Where(c => c.CategoryName.ToLower().Contains(keyword))
                            .ToList();
            dgvCategories.DataSource = filtered;

            if (dgvCategories.Columns["CategoryID"] != null)
                dgvCategories.Columns["CategoryID"].Visible = false;
        }
    }
}
