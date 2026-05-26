using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RutasPracticass_6932077.Models;

namespace RutasPracticass_6932077.Data
{
    public class RutasPracticass_6932077Context : DbContext
    {
        public RutasPracticass_6932077Context (DbContextOptions<RutasPracticass_6932077Context> options)
            : base(options)
        {
        }

        public DbSet<RutasPracticass_6932077.Models.Oficina> Oficina { get; set; } = default!;
        public DbSet<RutasPracticass_6932077.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<RutasPracticass_6932077.Models.Empleado> Empleado { get; set; } = default!;
        public DbSet<RutasPracticass_6932077.Models.EmpleadoContable> EmpleadoContable { get; set; } = default!;
        public DbSet<RutasPracticass_6932077.Models.EmpleadoDeveloper> EmpleadoDeveloper { get; set; } = default!;
    }
}
