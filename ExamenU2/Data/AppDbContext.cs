/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenU2.Data
{
    public class AppDbContext
    {

    }
}*/

using Microsoft.EntityFrameworkCore;
using PlanillaAPI.Models;

namespace PlanillaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Planilla> Planillas { get; set; }
        public DbSet<DetallePlanilla> DetallesPlanilla { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>()
                .HasIndex(e => e.Documento)
                .IsUnique();
        }
    }
}