using GestionDeVehiculos.BL;
using GestionDeVehiculos.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestionDeVehiculos.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculosController : ControllerBase
    {
        private readonly IVehiculoBL _vehiculoBL;

        public VehiculosController(IVehiculoBL vehiculoBL)
        {
            _vehiculoBL = vehiculoBL;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Crear(Vehiculo vehiculo)
        {
            await _vehiculoBL.AgregarAsync(vehiculo);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = vehiculo.Id }, vehiculo);
        }

        // READ - Listar
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var vehiculos = await _vehiculoBL.ObtenerAsync();
            return Ok(vehiculos);
        }

        // READ - Por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var vehiculo = await _vehiculoBL.ObtenerPorIdAsync(id);
            if (vehiculo == null)
                return NotFound();

            return Ok(vehiculo);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Vehiculo vehiculo)
        {
            var existente = await _vehiculoBL.ObtenerPorIdAsync(id);
            if (existente == null)
                return NotFound();

            await _vehiculoBL.ActualizarAsync(id, vehiculo);
            return Ok();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var existente = await _vehiculoBL.ObtenerPorIdAsync(id);
            if (existente == null)
                return NotFound();

            await _vehiculoBL.EliminarAsync(id);
            return Ok();
        }
    }
}
