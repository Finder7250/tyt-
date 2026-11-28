using System;
using System.Collections.Generic;

namespace ElectronicsShop.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Новый";
        public List<OrderItem> Items { get; set; } = new();
    }
}