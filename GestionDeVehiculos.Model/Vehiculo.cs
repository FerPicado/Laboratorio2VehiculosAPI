using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeVehiculos.Model
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public Marca Marca { get; set; }
        public int Anio { get; set; }
        public string Modelo { get; set; } = string.Empty;
        public bool DobleTraccion { get; set; }
    }
}


