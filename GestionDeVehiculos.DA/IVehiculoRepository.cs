using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.Model;

namespace GestionDeVehiculos.DA
{
    public interface IVehiculoRepository
    {
        Task<IEnumerable<Vehiculo>> ObtenerAsync();
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Vehiculo vehiculo);
        Task ActualizarAsync(Vehiculo vehiculo);
        Task EliminarAsync(int id);


    }
}
