using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.DA;
using GestionDeVehiculos.Model;

namespace GestionDeVehiculos.BL
{
    public class VehiculoBL : IVehiculoBL
    {
        private readonly IVehiculoRepository _repository;

        public VehiculoBL(IVehiculoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Vehiculo>> ObtenerAsync()
        {
            return await _repository.ObtenerAsync();
        }

        public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task AgregarAsync(Vehiculo vehiculo)
        {
            await _repository.AgregarAsync(vehiculo);
        }

        public async Task ActualizarAsync(int id, Vehiculo vehiculo)
        {
            var existente = await _repository.ObtenerPorIdAsync(id);
            if (existente == null)
                return;

            existente.Marca = vehiculo.Marca;
            existente.Anio = vehiculo.Anio;
            existente.Modelo = vehiculo.Modelo;
            existente.DobleTraccion = vehiculo.DobleTraccion;

            await _repository.ActualizarAsync(existente);
        }

        public async Task EliminarAsync(int id)
        {
            await _repository.EliminarAsync(id);
        }
    }
}
