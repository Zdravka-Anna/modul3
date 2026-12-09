
using System;
using System.Linq;
using Variant1_Library;
using Variant2_Shop;
using Variant3_University;
using Variant4_Clinic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ==================== ВАРІАНТ 1: БІБЛІОТЕКА ====================
//using var db = new LibraryContext();
//var allAuthors = db.authors.ToList();
//var allBooks = db.books.ToList();
//var allLoans = db.loans.ToList();
//Console.WriteLine($"Library OK: authors={allAuthors.Count}, books={allBooks.Count}, loans={allLoans.Count}");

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
using var db = new ClinicContext();
var allDoctors = db.doctors.ToList();
var allPatients = db.patients.ToList();
var allAppointments = db.appointments.ToList();
Console.WriteLine($"Clinic OK: doctors={allDoctors.Count}, patients={allPatients.Count}, appointments={allAppointments.Count}");

List<string> Task1(string specialty)
{
    var list = allDoctors
        .Where(d => d.specialty.ToLower() == specialty.ToLower())
        .Select(d => new
        {
            d.name,
            patientsCount = allAppointments
                .Where(a => a.doctor_id == d.id)
                .Select(a => a.patient_id)
                .Distinct()
                .Count()
        })
        .OrderByDescending(x => x.patientsCount)
        .ThenBy(x => x.name)
        .Select(x => $"{x.name} (пацієнтів: {x.patientsCount})")
        .ToList();
    return list;
}

Console.WriteLine("\n=== Завдання 1 ===");
foreach (var p in Task1("Терапевт"))
    Console.WriteLine(p);


Dictionary<string, int> Task2()
{
    var dict = allPatients
        .Where(p => p.birth_year > 1996)
        .ToDictionary(
            p => p.name,
            p => allAppointments.Count(a => a.patient_id == p.id)
        );
    return dict;
}

Console.WriteLine("\n=== Завдання 2 ===");
foreach (var pair in Task2())
    Console.WriteLine($"{pair.Key}: {pair.Value} візитів");



void Task3()
{
    var stats = allDoctors
        .Select(d =>
        {
            var prices = allAppointments
                .Where(a => a.doctor_id == d.id && a.cost != null)
                .Select(a => a.cost!.Value)
                .ToList();

            return new
            {
                d.name,
                sum = prices.Any() ? prices.Sum() : 0m,
                avg = prices.Any() ? prices.Average() : 0m,
                min = prices.Any() ? prices.Min() : 0m,
                max = prices.Any() ? prices.Max() : 0m
            };
        })
        .ToList();

    foreach (var s in stats)
    {
        Console.WriteLine($"{s.name}: сума={s.sum}, середня={s.avg}, мін={s.min}, макс={s.max}");
    }
}

Console.WriteLine("\n=== Завдання 3 ===");
Task3();
