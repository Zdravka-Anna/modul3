using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ==================== ВАРІАНТ 1: БІБЛІОТЕКА ====================
namespace Variant1_Library
{
    [Table("authors")]
    public class Author
    {
        [Key] public int id { get; set; }
        public string name { get; set; } = "";
        public string country { get; set; } = "";
    }

    [Table("books")]
    public class Book
    {
        [Key] public int id { get; set; }
        public string title { get; set; } = "";
        public int author_id { get; set; }
        public short year { get; set; }
        public decimal price { get; set; }
        public string genre { get; set; } = "";
    }

    [Table("loans")]
    public class Loan
    {
        [Key] public int id { get; set; }
        public int book_id { get; set; }
        public string reader { get; set; } = "";
        public DateOnly loan_date { get; set; }
        public DateOnly? return_date { get; set; }
    }

    public class LibraryContext : DbContext
    {
        public DbSet<Author> authors { get; set; }
        public DbSet<Book> books { get; set; }
        public DbSet<Loan> loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql("Host=localhost;Port=5432;Database=library_db_v1;Username=postgres;Password=13092006;");
    }
}

// ==================== ВАРІАНТ 2: ІНТЕРНЕТ-МАГАЗИН ====================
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

// ==================== ВАРІАНТ 3: УНІВЕРСИТЕТ ====================
namespace Variant3_University
{
    [Table("students")]
    public class Student
    {
        [Key] public int id { get; set; }
        public string name { get; set; } = "";
        public string group_name { get; set; } = "";
    }

    [Table("courses")]
    public class Course
    {
        [Key] public int id { get; set; }
        public string title { get; set; } = "";
        public short credits { get; set; }
        public string teacher { get; set; } = "";
    }

    [Table("enrollments")]
    public class Enrollment
    {
        [Key] public int id { get; set; }
        public int student_id { get; set; }
        public int course_id { get; set; }
        public short? grade { get; set; }
    }

    public class UniversityContext : DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Enrollment> enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql("Host=localhost;Port=5432;Database=university_db_v3;Username=postgres;Password=13092006;");
    }
}

// ==================== ВАРІАНТ 4: ПОЛІКЛІНІКА ====================
namespace Variant4_Clinic
{
    [Table("doctors")]
    public class Doctor
    {
        [Key] public int id { get; set; }
        public string name { get; set; } = "";
        public string specialty { get; set; } = "";
    }

    [Table("patients")]
    public class Patient
    {
        [Key] public int id { get; set; }
        public string name { get; set; } = "";
        public short birth_year { get; set; }
    }

    [Table("appointments")]
    public class Appointment
    {
        [Key] public int id { get; set; }
        public int doctor_id { get; set; }
        public int patient_id { get; set; }
        public DateTime appointment_date { get; set; }
        public decimal? cost { get; set; }
    }

    public class ClinicContext : DbContext
    {
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Appointment> appointments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql("Host=localhost;Port=5432;Database=clinic_db_v4;Username=postgres;Password=13092006;");
    }
}