using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Tests
{
    public class GestorVideojuegosTests
    {
        private GestorVideojuegos CrearGestorCon8Juegos()
        {
            var gestor = new GestorVideojuegos();
            gestor.AgregarJuego(new Videojuego("Celeste", "Extremely OK Games", 8));
            gestor.AgregarJuego(new Videojuego("Hollow Knight", "Team Cherry", 40));
            gestor.AgregarJuego(new Videojuego("Minecraft", "Mojang", 100));
            gestor.AgregarJuego(new Videojuego("Tetris", "Alexey Pajitnov", 5));
            gestor.AgregarJuego(new Videojuego("Portal 2", "Valve", 10));
            gestor.AgregarJuego(new Videojuego("Stardew Valley", "ConcernedApe", 60));
            gestor.AgregarJuego(new Videojuego("Hades", "Supergiant", 25));
            gestor.AgregarJuego(new Videojuego("Zelda: BOTW", "Nintendo", 120));
            return gestor;
        }

        [Fact]
        public void Constructor_InstanciaNueva_CatalogoVacioEIndependiente()
        {
            // Arrange & Act
            var gestor1 = new GestorVideojuegos();
            var gestor2 = new GestorVideojuegos();

            // Assert
            Assert.NotNull(gestor1.JuegosDisponibles);
            Assert.Empty(gestor1.JuegosDisponibles);
            Assert.NotSame(gestor1.JuegosDisponibles, gestor2.JuegosDisponibles);
        }

        [Fact]
        public void AgregarJuego_NuevoYDuplicado_AgregaSinDuplicar()
        {
            // Arrange
            var gestor = CrearGestorCon8Juegos();
            var nuevo = new Videojuego("Elden Ring", "FromSoftware", 90);

            // Act
            gestor.AgregarJuego(nuevo);
            gestor.AgregarJuego(nuevo);

            // Assert
            Assert.Equal(9, gestor.JuegosDisponibles.Count);
        }

        [Fact]
        public void EliminarJuegoYPorIndice_ValidosEInvalidos_RetornaBooleanoCorrecto()
        {
            // Arrange
            var gestor = CrearGestorCon8Juegos();
            var celeste = gestor.JuegosDisponibles[0];

            // Act & Assert (eliminación válida por objeto)
            Assert.True(gestor.EliminarJuego(celeste));
            Assert.Equal(7, gestor.JuegosDisponibles.Count);

            // Act & Assert (eliminación válida por índice)
            Assert.True(gestor.EliminarPorIndice(0));
            Assert.Equal(6, gestor.JuegosDisponibles.Count);

            // Act & Assert (inválidos)
            Assert.False(gestor.EliminarJuego(new Videojuego("Inexistente", "Estudio", 10)));
            Assert.False(gestor.EliminarPorIndice(-1));
            Assert.False(gestor.EliminarPorIndice(99));
            Assert.Equal(6, gestor.JuegosDisponibles.Count);
        }

        [Fact]
        public void BuscarPorTitulo_CoincidenciaParcialYSinCoincidencia_RetornaResultadosEsperados()
        {
            // Arrange
            var gestor = CrearGestorCon8Juegos();

            // Act
            var encontrados = gestor.BuscarPorTitulo("KNIGHT");
            var vacio = gestor.BuscarPorTitulo("xyz");

            // Assert
            Assert.Single(encontrados);
            Assert.Equal("Hollow Knight", encontrados[0].Titulo);
            Assert.Empty(vacio);
        }

        [Fact]
        public void LimpiarCatalogo_CatalogoPoblado_DejaListaVacia()
        {
            // Arrange
            var gestor = CrearGestorCon8Juegos();

            // Act
            gestor.LimpiarCatalogo();

            // Assert
            Assert.Empty(gestor.JuegosDisponibles);
        }

        [Fact]
        public void Operaciones_CatalogoVacio_NoLanzanExcepcion()
        {
            // Arrange
            var gestor = new GestorVideojuegos();

            // Act & Assert
            Assert.Empty(gestor.BuscarPorTitulo("Hades"));
            Assert.False(gestor.EliminarJuego(new Videojuego("Hades", "Supergiant", 25)));
            Assert.False(gestor.EliminarPorIndice(0));
        }
    }
}