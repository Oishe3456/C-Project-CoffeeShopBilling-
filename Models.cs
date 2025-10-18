using System;

namespace CoffeeShopBilling.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime JoinDate { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int CategoryID { get; set; }

        public string CategoryName { get; set; }

        public int Stock { get; set; }

        public string DisplayName => $"{ProductName} (${Price:0.00}) — Stock: {Stock}";
    }

    public class InventoryItem
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; }
        public decimal StockQuantity { get; set; }
        public decimal ReorderLevel { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int UserID { get; set; }
        public int? CustomerID { get; set; }
        public string UserName { get; set; }
        public string CustomerName { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total => Quantity * UnitPrice;
    }

    public static class CurrentUser
    {
        public static User User { get; set; }
    }
}
