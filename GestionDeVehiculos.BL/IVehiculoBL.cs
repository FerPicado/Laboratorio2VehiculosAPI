using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.Model;

namespace GestionDeVehiculos.BL
{
    public interface IVehiculoBL
    {
        Task<IEnumerable<Vehiculo>> ObtenerAsync();
        Task<Vehiculo?> ObtenerPorIdAsync(int id);

        Task AgregarAsync(Vehiculo vehiculo);

        Task ActualizarAsync(int id, Vehiculo vehiculo);

        Task EliminarAsync(int id);
    }
}
