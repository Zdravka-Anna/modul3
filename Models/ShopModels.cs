using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Variant2_Shop
{
    [Table("customers")]
    public class Customer
    {
        [Key] public int id { get; set; }
        public string name { get; set; } = "";
        public string city { get; set; } = "";
    }

    [Table("products")]
    public class Product
    {
        [Key] public int id { get; set; }
        public string name { get; set; } = "";
        public string category { get; set; } = "";
        public decimal price { get; set; }
    }

    [Table("orders")]
    public class Order
    {
        [Key] public int id { get; set; }
        public int customer_id { get; set; }
        public DateTime order_date { get; set; }
    }

    [Table("order_items")]
    public class OrderItem
    {
        [Key] public int id { get; set; }
        public int order_id { get; set; }
        public int product_id { get; set; }
        public int qty { get; set; }
    }

    public class ShopContext : DbContext
    {
        public DbSet<Customer> customers { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderItem> order_items { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql("Host=localhost;Port=5432;Database=shop_db_v2;Username=postgres;Password=13092006;");
    }
}