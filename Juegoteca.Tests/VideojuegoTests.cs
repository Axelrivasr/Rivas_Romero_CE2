using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Tests
{
    public class VideojuegoTests
    {
        [Fact]
        public void Constructor_ValoresValidos_AsignaPropiedadesCorrectamente()
        {
            // Arrange & Act
            var juego = new Videojuego("Hades", "Supergiant", 25);

            // Assert
            Assert.Equal("Hades", juego.Titulo);
            Assert.Equal("Supergiant", juego.Estudio);
            Assert.Equal(25, juego.HorasJuego);
        }

        [Fact]
        public void ToString_DatosValidos_RetornaFormatoEsperado()
        {
            // Arrange
            var juego = new Videojuego("Hades", "Supergiant", 25);

            // Act
            string resultado = juego.ToString();

            // Assert
            Assert.Equal("Hades - Supergiant (25 h)", resultado);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-50)]
        public void Constructor_HorasJuegoInvalidas_LanzaArgumentException(int horasInvalidas)
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new Videojuego("Hades", "Supergiant", horasInvalidas));
        }

        [Fact]
        public void Videojuego_ImplementaIVideojuego_ExponeMismasPropiedades()
        {
            // Arrange
            IVideojuego juego = new Videojuego("Celeste", "Extremely OK Games", 8);

            // Assert
            Assert.Equal("Celeste", juego.Titulo);
            Assert.Equal("Extremely OK Games", juego.Estudio);
            Assert.Equal(8, juego.HorasJuego);
            Assert.Equal("Celeste - Extremely OK Games (8 h)", juego.ToString());
        }
    }
}