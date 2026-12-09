using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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