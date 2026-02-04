using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionDeVehiculos.DA
{
    public class DBContexto : DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> options) : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}
