using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.DA;
using GestionDeVehiculos.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionDeVehiculos.BL.Tests
{
    public class VehiculoRepositoryTests
    {
        private DBContexto CrearContextoEnMemoria()
        {
            var options = new DbContextOptionsBuilder<DBContexto>()
                .UseInMemoryDatabase(databaseName: "VehiculosTestDB")
                .Options;

            return new DBContexto(options);
        }

        [Fact]
        public async Task AgregarVehiculo_GuardaCorrectamente()
        {
            // Arrange
            var contexto = CrearContextoEnMemoria();
            var repo = new VehiculoRepository(contexto);

            var vehiculo = new Vehiculo
            {
                Marca = Marca.Tesla,
                Anio = 2025,
                Modelo = "Model S",
                DobleTraccion = true
            };

            // Act
            await repo.AgregarAsync(vehiculo);
            var resultado = await contexto.Vehiculos.FirstOrDefaultAsync();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Model S", resultado.Modelo);
        }
    }
}
