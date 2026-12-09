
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
        .Join(allAppointments.Where(a => a.cost != null),
              d => d.id,
              a => a.doctor_id,
              (d, a) => new { d.name, cost = a.cost!.Value })
        .GroupBy(x => x.name)
        .Select(g => new
        {
            name = g.Key,
            sum = g.Sum(x => x.cost),
            avg = g.Average(x => x.cost),
            min = g.Min(x => x.cost),
            max = g.Max(x => x.cost)
        })
        .ToList();
    Console.WriteLine("\n=== Завдання 3 ===");
    foreach (var s in stats)
    {
        Console.WriteLine($"{s.name}: сума={s.sum}, середня={s.avg:F2}, мін={s.min}, макс={s.max}");
    }
}
Task3();

List<string> Task4()
{
    return allDoctors.Select(d => d.name)
        .Concat(allPatients.Select(p => p.name))
        .OrderBy(name => name)
        .ToList();
}

Console.WriteLine("\n=== Завдання 4 ===");
foreach (var name in Task4())
    Console.WriteLine(name);


void Task5()
{
    var result = allPatients
        .Join(allAppointments,
              p => p.id,
              a => a.patient_id,
              (p, a) => new { p.name, a.appointment_date })
        .GroupBy(x => x.name)
        .Select(g => new
        {
            name = g.Key,
            firstVisit = g.Min(x => x.appointment_date),
            lastVisit = g.Max(x => x.appointment_date)
        })
        .ToList();
    Console.WriteLine("\n=== Завдання 5 ===");
    foreach (var item in result)
    {
        Console.WriteLine($"{item.name}: перший — {item.firstVisit}, останній — {item.lastVisit}");
    }
}
Task5();

void Task6()
{
    var months = allAppointments
        .GroupBy(a => new { a.appointment_date.Year, a.appointment_date.Month })
        .Select(g => new
        {
            period = $"{g.Key.Month:D2}.{g.Key.Year}",
            count = g.Count(),
            totalCost = g.Where(a => a.cost != null).Sum(a => a.cost!.Value)
        })
        .OrderByDescending(x => x.totalCost)
        .ToList();

    Console.WriteLine("\n=== Завдання 6 ===");
    foreach (var m in months)
    {
        Console.WriteLine($"Місяць {m.period}: прийомів = {m.count}, сума = {m.totalCost} грн");
    }
}
Task6();

List<string> Task7()
{
    var visitsWithSpec = allAppointments
        .Join(allDoctors,
              a => a.doctor_id,
              d => d.id,
              (a, d) => new { a.patient_id, spec = d.specialty.ToLower() })
        .ToList();

    var list= allPatients
        .Where(p =>
            visitsWithSpec.Any(v => v.patient_id == p.id && v.spec == "терапевт") &&
            visitsWithSpec.Any(v => v.patient_id == p.id && v.spec == "хірург") &&
            !visitsWithSpec.Any(v => v.patient_id == p.id && v.spec == "офтальмолог"))
        .Select(p => p.name)
        .ToList();

    return list;

}
Console.WriteLine("\n=== Завдання 7 ===");
foreach (var patient in Task7())
    Console.WriteLine(patient);

string Task8(decimal p)
{
    var expensive = allAppointments
        .Where(a => a.cost != null && a.cost.Value > p)
        .ToList();

    var items = expensive
        .Select(a => $"Візит #{a.id} ({a.appointment_date}): {a.cost!.Value} грн")
        .ToList();

    decimal totalSum = expensive.Sum(a => a.cost!.Value);
    items.Add($"Загальна сума: {totalSum} грн");

    return string.Join("; ", items);
}
Console.WriteLine("\n=== Завдання 8 ===");
Console.WriteLine(Task8(500m));