using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.DA;
using GestionDeVehiculos.Model;
using Moq;
using Xunit;

namespace GestionDeVehiculos.BL.Tests
{
    public class AgregarAsync_Tests
    {
        [Fact]
        [Trait("Funcionalidad", "CrearAsync")]
        [Trait("Escenario", "VehiculoValido")]
        public async Task CrearAsync_VehiculoValido_LlamaAgregarAsync()
        {
            // Arrange
            var repoMock = new Mock<IVehiculoRepository>();
            var bl = new VehiculoBL(repoMock.Object);

            var vehiculo = new Vehiculo
            {
                Marca = Marca.Tesla,
                Anio = 2025,
                Modelo = "Model S",
                DobleTraccion = true
            };

            // Act
            await bl.AgregarAsync(vehiculo);

            // Assert
            repoMock.Verify(
                r => r.AgregarAsync(It.IsAny<Vehiculo>()),
                Times.Once
            );
        }
    }
}
