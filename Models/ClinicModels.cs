using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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