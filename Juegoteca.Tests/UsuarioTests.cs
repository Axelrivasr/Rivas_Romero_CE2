using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Tests
{
    public class UsuarioTests
    {
        [Fact]
        public void Constructor_NombreValido_AsignaNombreYColeccionesVacias()
        {
            // Arrange & Act
            var usuario = new Usuario("Ana");

            // Assert
            Assert.Equal("Ana", usuario.Nombre);
            Assert.NotNull(usuario.Colecciones);
            Assert.Empty(usuario.Colecciones);
        }

        [Fact]
        public void CrearColeccion_NombreNuevoYDuplicado_CreaListaVaciaYLanzaExcepcionSiExiste()
        {
            // Arrange
            var usuario = new Usuario("Ana");

            // Act
            usuario.CrearColeccion("Pendientes");

            // Assert
            Assert.True(usuario.Colecciones.ContainsKey("Pendientes"));
            Assert.Empty(usuario.Colecciones["Pendientes"]);
            Assert.Throws<InvalidOperationException>(() => usuario.CrearColeccion("Pendientes"));
        }

        [Fact]
        public void AgregarJuegoAColeccion_DuplicadosYColeccionInexistente_EvitaDuplicadosYLanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario("Ana");
            usuario.CrearColeccion("Pendientes");
            var celeste = new Videojuego("Celeste", "Extremely OK Games", 8);

            // Act
            usuario.AgregarJuegoAColeccion("Pendientes", celeste);
            usuario.AgregarJuegoAColeccion("Pendientes", celeste);

            // Assert
            Assert.Single(usuario.Colecciones["Pendientes"]);
            Assert.Throws<KeyNotFoundException>(() =>
                usuario.AgregarJuegoAColeccion("NoExiste", celeste));
        }

        [Fact]
        public void ContarJuegos_VariasColeccionesYSinColecciones_RetornaConteoCorrecto()
        {
            // Arrange
            var usuario = new Usuario("Ana");
            Assert.Equal(0, usuario.ContarJuegos());

            usuario.CrearColeccion("Pendientes");
            usuario.CrearColeccion("Completados");
            usuario.AgregarJuegoAColeccion("Pendientes", new Videojuego("Celeste", "Extremely OK Games", 8));
            usuario.AgregarJuegoAColeccion("Completados", new Videojuego("Hades", "Supergiant", 25));

            // Act
            int total = usuario.ContarJuegos();

            // Assert
            Assert.Equal(2, total);
        }

        [Fact]
        public void ObtenerYEliminarColeccion_ColeccionExistente_RetornaListaYEliminaUnaSolaVez()
        {
            // Arrange
            var usuario = new Usuario("Ana");
            usuario.CrearColeccion("Pendientes");
            var juego = new Videojuego("Celeste", "Extremely OK Games", 8);
            usuario.AgregarJuegoAColeccion("Pendientes", juego);

            // Act
            var obtenida = usuario.ObtenerColeccion("Pendientes");
            bool primeraEliminacion = usuario.EliminarColeccion("Pendientes");
            bool segundaEliminacion = usuario.EliminarColeccion("Pendientes");

            // Assert
            Assert.Single(obtenida);
            Assert.True(primeraEliminacion);
            Assert.False(segundaEliminacion);
        }

        [Fact]
        public void Colecciones_DosUsuariosDistintos_SonIndependientes()
        {
            // Arrange
            var usuario1 = new Usuario("Ana");
            var usuario2 = new Usuario("Luis");

            // Act
            usuario1.CrearColeccion("Favoritos");

            // Assert
            Assert.True(usuario1.Colecciones.ContainsKey("Favoritos"));
            Assert.False(usuario2.Colecciones.ContainsKey("Favoritos"));
        }
    }
}