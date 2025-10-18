using CoffeeShopBilling.Models;
using CoffeeShopBilling.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopBilling.Forms
{
    public partial class BillingForm : Form
    {
        private CustomerService customerService;
        private ProductService productService;
        private OrderService orderService;
        private List<OrderItem> cartItems;
        private Customer currentCustomer;
        private User currentUser;
        private List<Product> loadedProducts;

        public BillingForm(User loggedInUser)
        {
            InitializeComponent();
            customerService = new CustomerService();
            productService = new ProductService();
            orderService = new OrderService();
            currentUser = loggedInUser;
            cartItems = new List<OrderItem>();
            LoadProducts();
            LoadOrders();

            if(loggedInUser.Role.Equals("Admin"))
            {
                this.btnLogout.Hide();
            }
        }

        private void LoadProducts()
        {
            loadedProducts = productService.GetAllProducts();
            var sorted = loadedProducts.OrderByDescending(p => p.Stock).ThenBy(p => p.ProductName).ToList();

            cmbProducts.DataSource = null;
            cmbProducts.DataSource = sorted;
            cmbProducts.DisplayMember = "DisplayName";
            cmbProducts.ValueMember = "ProductID";
        }

        private void LoadOrders()
        {
            dgvOrders.Columns.Clear();
            dgvOrders.Rows.Clear();

            dgvOrders.Columns.Add("OrderID", "ID");
            dgvOrders.Columns.Add("CustomerName", "Customer");
            dgvOrders.Columns.Add("TotalAmount", "Total");
            dgvOrders.Columns.Add("OrderDate", "Date");

            DataGridViewImageColumn eyeCol = new DataGridViewImageColumn();
            eyeCol.Name = "ViewReceipt";
            eyeCol.HeaderText = "Receipt";
            eyeCol.Image = Properties.Resources.eye_open;
            eyeCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            eyeCol.Width = 32;
            dgvOrders.Columns.Add(eyeCol);

            var orders = orderService.GetAllOrders();
            foreach (var order in orders)
            {
                dgvOrders.Rows.Add(order.OrderID, order.CustomerName, order.TotalAmount, order.OrderDate);
            }
        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            string phone = txtPhoneSearch.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Please enter a phone number.");
                return;
            }
            currentCustomer = customerService.GetCustomerByPhone(phone);
            if (currentCustomer != null)
            {
                lblCustomerInfo.Text = $"Customer: {currentCustomer.FirstName} {currentCustomer.LastName} ({currentCustomer.PhoneNumber})";
            }
            else
            {
                AddCustomerForm addForm = new AddCustomerForm(phone);
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    currentCustomer = customerService.GetCustomerByPhone(phone);
                    if (currentCustomer != null)
                    {
                        lblCustomerInfo.Text = $"Customer: {currentCustomer.FirstName} {currentCustomer.LastName} ({currentCustomer.PhoneNumber})";
                    }
                }
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem is Product selectedProduct)
            {
                int qty = (int)numQuantity.Value;
                if (qty <= 0) return;

                int currentStock = productService.GetStock(selectedProduct.ProductID);
                if (currentStock < qty)
                {
                    MessageBox.Show($"Not enough stock. Available: {currentStock}", "Stock insufficient", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadProducts(); 
                    return;
                }

                var existing = cartItems.FirstOrDefault(i => i.ProductID == selectedProduct.ProductID);
                if (existing != null)
                {
                    if (currentStock < existing.Quantity + qty)
                    {
                        MessageBox.Show($"Cannot add {qty}. Current in cart: {existing.Quantity}. Available: {currentStock}", "Stock insufficient", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existing.Quantity += qty;
                }
                else
                {
                    cartItems.Add(new OrderItem
                    {
                        ProductID = selectedProduct.ProductID,
                        ProductName = selectedProduct.ProductName,
                        Quantity = qty,
                        UnitPrice = selectedProduct.Price
                    });
                }
                RefreshCart();
            }
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                int index = dgvCart.SelectedRows[0].Index;
                if (index >= 0 && index < cartItems.Count)
                {
                    cartItems.RemoveAt(index);
                    RefreshCart();
                }
            }
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;
            foreach (var item in cartItems)
            {
                var product = loadedProducts.FirstOrDefault(p => p.ProductID == item.ProductID);
                string nameToShow = product != null ? product.ProductName : item.ProductName;
                decimal lineTotal = item.Quantity * item.UnitPrice;
                dgvCart.Rows.Add(nameToShow, item.Quantity, item.UnitPrice, lineTotal);
                total += lineTotal;
            }
            lblTotal.Text = $"Total: {total:C}";
        }

        private void btnSaveBill_Click(object sender, EventArgs e)
        {
            if (currentCustomer == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            Order newOrder = new Order
            {
                TotalAmount = cartItems.Sum(i => i.Quantity * i.UnitPrice),
                UserID = currentUser.UserID,
                CustomerID = currentCustomer.CustomerID
            };

            try
            {
                int orderId = orderService.CreateOrder(newOrder, cartItems);
                MessageBox.Show("Order saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowReceipt(orderId);
                cartItems.Clear();
                RefreshCart();
                LoadProducts();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvOrders.Columns[e.ColumnIndex].Name == "ViewReceipt")
            {
                int orderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value);
                ShowReceipt(orderId);
            }
        }

        private void ShowReceipt(int orderId)
        {
            var order = orderService.GetOrderById(orderId);
            var items = orderService.GetOrderItems(orderId);

            Form receiptForm = new Form();
            receiptForm.Text = $"Receipt #{orderId}";
            receiptForm.Size = new Size(420, 640);
            receiptForm.StartPosition = FormStartPosition.CenterScreen;
            receiptForm.BackColor = Color.White;

            PictureBox logo = new PictureBox
            {
                Image = Properties.Resources.coffee_cup,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(80, 80),
                Location = new Point(160, 10)
            };

            Label title = new Label
            {
                Text = "☕ Coffee Shop Receipt",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.SaddleBrown,
                AutoSize = true,
                Location = new Point(90, 100)
            };

            TextBox details = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Location = new Point(20, 140),
                Size = new Size(360, 420),
                Font = new Font("Consolas", 10)
            };

            details.Text = $"Receipt ID: {orderId}\r\n" +
                $"Customer: {order.CustomerName}\r\n" +
                $"Date: {order.OrderDate}\r\n" +
                "----------------------------------\r\n";
            foreach (var item in items)
            {
                details.Text += $"{item.ProductName} x {item.Quantity} @ {item.UnitPrice:C} = {(item.Quantity * item.UnitPrice):C}\r\n";
            }
            details.Text += "----------------------------------\r\n";
            details.Text += $"TOTAL: {order.TotalAmount:C}\r\n";

            receiptForm.Controls.AddRange(new Control[] { logo, title, details });
            receiptForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.User = null;
            this.Close();
        }
    }
}
