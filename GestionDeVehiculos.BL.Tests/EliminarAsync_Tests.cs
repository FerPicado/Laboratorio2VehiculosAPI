using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeVehiculos.DA;
using Moq;

namespace GestionDeVehiculos.BL.Tests
{
    public class EliminarAsync_Tests
    {
        [Fact]
        [Trait("Funcionalidad", "EliminarAsync")]
        [Trait("Escenario", "IdValido")]
        public async Task EliminarAsync_IdValido_LlamaEliminarAsync()
        {
            // Arrange
            var repoMock = new Mock<IVehiculoRepository>();
            var bl = new VehiculoBL(repoMock.Object);

            // Act
            await bl.EliminarAsync(1);

            // Assert
            repoMock.Verify(
                r => r.EliminarAsync(1),
                Times.Once
            );
        }

        [Fact]
        [Trait("Funcionalidad", "EliminarAsync")]
        [Trait("Escenario", "RepoLanzaExcepcion")]
        public async Task EliminarAsync_RepoLanzaExcepcion_PropagaExcepcion()
        {
            // Arrange
            var repoMock = new Mock<IVehiculoRepository>();
            repoMock
                .Setup(r => r.EliminarAsync(It.IsAny<int>()))
                .ThrowsAsync(new System.Exception("Error"));

            var bl = new VehiculoBL(repoMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(() => bl.EliminarAsync(1));
        }
    }
}