using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CoffeeShopBilling.Models;
using CoffeeShopBilling.Services;

namespace CoffeeShopBilling.Forms
{
    public partial class ProductsForm : Form
    {
        private ProductService productService;
        private CategoryService categoryService;
        private Product selectedProduct = null;

        public ProductsForm()
        {
            InitializeComponent();
            productService = new ProductService();
            categoryService = new CategoryService();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var categories = categoryService.GetAllCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                var products = productService.GetAllProducts();

                var displayList = products.Select(p => new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Price,
                    Category = categoryService.GetCategoryById(p.CategoryID)?.CategoryName,
                    Stock = p.Stock
                }).ToList();

                dgvProducts.DataSource = displayList;

                if (dgvProducts.Columns["ProductID"] != null)
                    dgvProducts.Columns["ProductID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = (int)dgvProducts.SelectedRows[0].Cells["ProductID"].Value;
            var product = productService.GetProductById(productId);

            if (product == null) return;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete {product.ProductName}?",
                                                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (productService.DeleteProduct(product.ProductID))
                {
                    MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Delete failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int productId = (int)dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value;
                selectedProduct = productService.GetProductById(productId);

                if (selectedProduct != null)
                {
                    txtProductName.Text = selectedProduct.ProductName;
                    txtPrice.Text = selectedProduct.Price.ToString();
                    cmbCategory.SelectedValue = selectedProduct.CategoryID;
                    numStock.Value = selectedProduct.Stock;
                    btnAdd.Text = "💾 Update Product";
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCategory.SelectedItem == null)
                {
                    MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Category selectedCategoryObj = (Category)cmbCategory.SelectedItem;
                int stock = (int)numStock.Value;

                if (selectedProduct == null)
                {
                    Product newProduct = new Product
                    {
                        ProductName = txtProductName.Text.Trim(),
                        Price = price,
                        CategoryID = selectedCategoryObj.CategoryID,
                        Stock = stock
                    };

                    if (productService.AddProduct(newProduct))
                    {
                        MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    selectedProduct.ProductName = txtProductName.Text.Trim();
                    selectedProduct.Price = price;
                    selectedProduct.CategoryID = selectedCategoryObj.CategoryID;
                    selectedProduct.Stock = stock;

                    if (productService.UpdateProduct(selectedProduct))
                    {
                        MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadProducts();
                        selectedProduct = null;
                        btnAdd.Text = "➕ Add Product";
                    }
                    else
                    {
                        MessageBox.Show("Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            var allProducts = productService.GetAllProducts();

            var filtered = allProducts
                .Where(p => p.ProductName.ToLower().Contains(keyword.ToLower()))
                .Select(p => new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Price,
                    Category = categoryService.GetCategoryById(p.CategoryID)?.CategoryName
                })
                .ToList();

            dgvProducts.DataSource = filtered;

            if (dgvProducts.Columns["ProductID"] != null)
                dgvProducts.Columns["ProductID"].Visible = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearForm();
        }


        private void ClearForm()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
            btnAdd.Text = "➕ Add Product";
            numStock.Value = 0;
        }
    }
}
