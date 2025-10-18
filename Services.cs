using CoffeeShopBilling.Models;
using CoffeeShopBilling.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace CoffeeShopBilling.Services
{
    public class AuthService
    {
        public User ValidateUser(string username, string password)
        {
            string query = "SELECT UserID, Username, Role FROM Users WHERE Username = @username AND Password = @password";
            SqlParameter[] parameters = {
                new SqlParameter("@username", username),
                new SqlParameter("@password", password)
            };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);
            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                return new User
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString(),
                    Role = row["Role"].ToString()
                };
            }
            return null;
        }
    }

    public class CategoryService
    {
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
            DataTable result = DatabaseUtility.ExecuteQuery(query);
            foreach (DataRow row in result.Rows)
            {
                categories.Add(new Category
                {
                    CategoryID = Convert.ToInt32(row["CategoryID"]),
                    CategoryName = row["CategoryName"].ToString()
                });
            }
            return categories;
        }

        public Category GetCategoryById(int categoryId)
        {
            string query = "SELECT CategoryID, CategoryName FROM Categories WHERE CategoryID = @id";
            SqlParameter[] parameters = { new SqlParameter("@id", categoryId) };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);
            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                return new Category
                {
                    CategoryID = Convert.ToInt32(row["CategoryID"]),
                    CategoryName = row["CategoryName"].ToString()
                };
            }
            return null;
        }

        public bool AddCategory(string categoryName)
        {
            string query = "INSERT INTO Categories (CategoryName) VALUES (@categoryName)";
            SqlParameter[] parameters = { new SqlParameter("@categoryName", categoryName) };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateCategory(Category category)
        {
            string query = "UPDATE Categories SET CategoryName = @name WHERE CategoryID = @id";
            SqlParameter[] parameters = {
            new SqlParameter("@name", category.CategoryName),
            new SqlParameter("@id", category.CategoryID)
        };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteCategory(int categoryId)
        {
            string query = "DELETE FROM Categories WHERE CategoryID = @id";
            SqlParameter[] parameters = { new SqlParameter("@id", categoryId) };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }
    }


    public class ProductService
    {
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            string query = @"
SELECT p.ProductID, p.ProductName, p.Price, p.CategoryID, c.CategoryName, ISNULL(p.Stock, 0) AS Stock
FROM Products p
LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
ORDER BY p.ProductName";
            DataTable result = DatabaseUtility.ExecuteQuery(query);
            foreach (DataRow row in result.Rows)
            {
                products.Add(new Product
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    CategoryID = row["CategoryID"] == DBNull.Value ? 0 : Convert.ToInt32(row["CategoryID"]),
                    CategoryName = row["CategoryName"] == DBNull.Value ? string.Empty : row["CategoryName"].ToString(),
                    Stock = Convert.ToInt32(row["Stock"])
                });
            }
            return products;
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            List<Product> products = new List<Product>();
            string query = @"
SELECT p.ProductID, p.ProductName, p.Price, p.CategoryID, c.CategoryName, ISNULL(p.Stock, 0) AS Stock
FROM Products p
LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
WHERE p.CategoryID = @categoryId
ORDER BY p.ProductName";
            SqlParameter[] parameters = {
                new SqlParameter("@categoryId", categoryId)
            };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);
            foreach (DataRow row in result.Rows)
            {
                products.Add(new Product
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    CategoryID = Convert.ToInt32(row["CategoryID"]),
                    CategoryName = row["CategoryName"].ToString(),
                    Stock = Convert.ToInt32(row["Stock"])
                });
            }
            return products;
        }

        public Product GetProductById(int productId)
        {
            string query = @"
SELECT p.ProductID, p.ProductName, p.Price, p.CategoryID, c.CategoryName, ISNULL(p.Stock, 0) AS Stock
FROM Products p
LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
WHERE p.ProductID = @id";

            SqlParameter[] parameters = { new SqlParameter("@id", productId) };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                return new Product
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    CategoryID = row["CategoryID"] == DBNull.Value ? 0 : Convert.ToInt32(row["CategoryID"]),
                    CategoryName = row["CategoryName"] == DBNull.Value ? string.Empty : row["CategoryName"].ToString(),
                    Stock = Convert.ToInt32(row["Stock"])
                };
            }
            return null;
        }


        public bool AddProduct(Product product)
        {
            string query = "INSERT INTO Products (ProductName, Price, CategoryID, Stock) VALUES (@name, @price, @categoryId, @stock)";
            SqlParameter[] parameters = {
                new SqlParameter("@name", product.ProductName),
                new SqlParameter("@price", product.Price),
                new SqlParameter("@categoryId", product.CategoryID),
                new SqlParameter("@stock", product.Stock)
            };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateProduct(Product product)
        {
            string query = @"UPDATE Products SET ProductName = @name, Price = @price, CategoryID = @categoryId, Stock = @stock WHERE ProductID = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@name", product.ProductName),
                new SqlParameter("@price", product.Price),
                new SqlParameter("@categoryId", product.CategoryID),
                new SqlParameter("@stock", product.Stock),
                new SqlParameter("@id", product.ProductID)
            };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteProduct(int productId)
        {
            string query = "DELETE FROM Products WHERE ProductID = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@id", productId)
            };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }

        public int GetStock(int productId)
        {
            string query = "SELECT ISNULL(Stock,0) FROM Products WHERE ProductID = @id";
            var res = DatabaseUtility.ExecuteScalar(query, new SqlParameter[] { new SqlParameter("@id", productId) });
            return Convert.ToInt32(res ?? 0);
        }

        public bool ChangeStock(int productId, int delta, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            string query = "UPDATE Products SET Stock = Stock + @delta WHERE ProductID = @id";
            var parameters = new SqlParameter[] {
                new SqlParameter("@delta", delta),
                new SqlParameter("@id", productId)
            };

            if (connection != null && transaction != null)
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE Products SET Stock = Stock + @delta WHERE ProductID = @id", connection, transaction))
                {
                    cmd.Parameters.AddRange(parameters);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
            else
            {
                return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
            }
        }
    }

    public class CustomerService
    {
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();
            string query = "SELECT CustomerID, FirstName, LastName, PhoneNumber, JoinDate FROM Customers ORDER BY FirstName";
            DataTable result = DatabaseUtility.ExecuteQuery(query);
            foreach (DataRow row in result.Rows)
            {
                customers.Add(new Customer
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    PhoneNumber = row["PhoneNumber"].ToString(),
                    JoinDate = Convert.ToDateTime(row["JoinDate"])
                });
            }
            return customers;
        }

        public Customer GetCustomerByPhone(string phoneNumber)
        {
            string query = "SELECT CustomerID, FirstName, LastName, PhoneNumber, JoinDate FROM Customers WHERE PhoneNumber = @phone";
            SqlParameter[] parameters = {
                new SqlParameter("@phone", phoneNumber)
            };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);
            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                return new Customer
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    PhoneNumber = row["PhoneNumber"].ToString(),
                    JoinDate = Convert.ToDateTime(row["JoinDate"])
                };
            }
            return null;
        }

        public bool AddCustomer(Customer customer)
        {
            string query = "INSERT INTO Customers (FirstName, LastName, PhoneNumber) VALUES (@firstName, @lastName, @phone)";
            SqlParameter[] parameters = {
                new SqlParameter("@firstName", customer.FirstName),
                new SqlParameter("@lastName", customer.LastName ?? (object)DBNull.Value),
                new SqlParameter("@phone", customer.PhoneNumber ?? (object)DBNull.Value)
            };
            return DatabaseUtility.ExecuteNonQuery(query, parameters) > 0;
        }
    }

    public class OrderService
    {
        private ProductService productService = new ProductService();
        public int CreateOrder(Order order, List<OrderItem> orderItems)
        {
            using (SqlConnection connection = DatabaseUtility.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string orderQuery = "INSERT INTO Orders (TotalAmount, UserID, CustomerID, OrderDate) OUTPUT INSERTED.OrderID VALUES (@total, @userId, @customerId, GETDATE())";
                        using (SqlCommand command = new SqlCommand(orderQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@total", order.TotalAmount);
                            command.Parameters.AddWithValue("@userId", order.UserID);
                            command.Parameters.AddWithValue("@customerId", order.CustomerID ?? (object)DBNull.Value);
                            int orderId = (int)command.ExecuteScalar();

                            foreach (var item in orderItems)
                            {
                                string stockUpdateQuery = "UPDATE Products SET Stock = Stock - @qty WHERE ProductID = @productId AND Stock >= @qty";
                                using (SqlCommand stockCmd = new SqlCommand(stockUpdateQuery, connection, transaction))
                                {
                                    stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                                    stockCmd.Parameters.AddWithValue("@productId", item.ProductID);
                                    int stockRows = stockCmd.ExecuteNonQuery();
                                    if (stockRows == 0)
                                    {
                                        throw new Exception($"Insufficient stock for product ID {item.ProductID}.");
                                    }
                                }

                                string itemQuery = "INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice) VALUES (@orderId, @productId, @quantity, @unitPrice)";
                                using (SqlCommand itemCommand = new SqlCommand(itemQuery, connection, transaction))
                                {
                                    itemCommand.Parameters.AddWithValue("@orderId", orderId);
                                    itemCommand.Parameters.AddWithValue("@productId", item.ProductID);
                                    itemCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                                    itemCommand.Parameters.AddWithValue("@unitPrice", item.UnitPrice);
                                    itemCommand.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            return orderId;
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();
            string query = @"
SELECT o.OrderID, o.TotalAmount, o.OrderDate, u.Username, ISNULL(c.FirstName + ' ' + c.LastName, '') AS CustomerName
FROM Orders o
INNER JOIN Users u ON o.UserID = u.UserID
LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
ORDER BY o.OrderDate DESC";
            DataTable result = DatabaseUtility.ExecuteQuery(query);
            foreach (DataRow row in result.Rows)
            {
                orders.Add(new Order
                {
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    UserName = row["Username"].ToString(),
                    CustomerName = row["CustomerName"].ToString()
                });
            }
            return orders;
        }

        public Order GetOrderById(int orderId)
        {
            string query = @"
SELECT o.OrderID, o.TotalAmount, o.OrderDate, u.Username, ISNULL(c.FirstName + ' ' + c.LastName, '') AS CustomerName
FROM Orders o
INNER JOIN Users u ON o.UserID = u.UserID
LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
WHERE o.OrderID = @id";
            SqlParameter[] parameters = { new SqlParameter("@id", orderId) };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);
            if (result.Rows.Count > 0)
            {
                DataRow row = result.Rows[0];
                return new Order
                {
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    UserName = row["Username"].ToString(),
                    CustomerName = row["CustomerName"].ToString()
                };
            }
            return null;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            List<OrderItem> items = new List<OrderItem>();
            string query = @"
SELECT oi.OrderItemID, oi.ProductID, p.ProductName, oi.Quantity, oi.UnitPrice
FROM OrderItems oi
INNER JOIN Products p ON oi.ProductID = p.ProductID
WHERE oi.OrderID = @orderId";
            SqlParameter[] parameters = { new SqlParameter("@orderId", orderId) };
            DataTable result = DatabaseUtility.ExecuteQuery(query, parameters);
            foreach (DataRow row in result.Rows)
            {
                items.Add(new OrderItem
                {
                    OrderItemID = Convert.ToInt32(row["OrderItemID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString(),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"])
                });
            }
            return items;
        }


    }

    public class AdminService
    {
        private ProductService productService = new ProductService();
        private CustomerService customerService = new CustomerService();
        private OrderService orderService = new OrderService();

        public int GetTotalCustomers()
        {
            return customerService.GetAllCustomers().Count;
        }

        public int GetTotalProducts()
        {
            return productService.GetAllProducts().Count;
        }

        public int GetTotalOrders()
        {
            return orderService.GetAllOrders().Count;
        }

        public decimal GetTotalRevenue()
        {
            return orderService.GetAllOrders().Sum(o => o.TotalAmount);
        }

        public List<OrderItem> GetAllOrderItems()
        {
            var allOrders = orderService.GetAllOrders();
            List<OrderItem> allItems = new List<OrderItem>();
            foreach (var order in allOrders)
            {
                allItems.AddRange(orderService.GetOrderItems(order.OrderID));
            }
            return allItems;
        }

   
    }
}
