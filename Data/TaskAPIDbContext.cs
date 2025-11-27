using Microcore.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Microcore.Data
{
    public class TaskAPIDbContext : DbContext
    {
        public TaskAPIDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

    }
    
}
