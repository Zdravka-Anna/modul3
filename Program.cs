
using System;
using System.Linq;
using Variant1_Library;
using Variant2_Shop;
using Variant3_University;
using Variant4_Clinic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ==================== ВАРІАНТ 1: БІБЛІОТЕКА ====================
using var db = new LibraryContext();
var allAuthors = db.authors.ToList();
var allBooks = db.books.ToList();
var allLoans = db.loans.ToList();
Console.WriteLine($"Library OK: authors={allAuthors.Count}, books={allBooks.Count}, loans={allLoans.Count}");

// ==================== ВАРІАНТ 2: ІНТЕРНЕТ-МАГАЗИН ====================
// using var db = new ShopContext();
// var allCustomers = db.customers.ToList();
// var allProducts = db.products.ToList();
// var allOrders = db.orders.ToList();
// var allOrderItems = db.order_items.ToList();
// Console.WriteLine($"Shop OK: customers={allCustomers.Count}, products={allProducts.Count}, orders={allOrders.Count}, items={allOrderItems.Count}");

// ==================== ВАРІАНТ 3: УНІВЕРСИТЕТ ====================
// using var db = new UniversityContext();
// var allStudents = db.students.ToList();
// var allCourses = db.courses.ToList();
// var allEnrollments = db.enrollments.ToList();
// Console.WriteLine($"University OK: students={allStudents.Count}, courses={allCourses.Count}, enrollments={allEnrollments.Count}");

// ==================== ВАРІАНТ 4: ПОЛІКЛІНІКА ====================
// using var db = new ClinicContext();
// var allDoctors = db.doctors.ToList();
// var allPatients = db.patients.ToList();
// var allAppointments = db.appointments.ToList();
// Console.WriteLine($"Clinic OK: doctors={allDoctors.Count}, patients={allPatients.Count}, appointments={allAppointments.Count}");