using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests
{
    public class ServicioVideojuegosTests
    {
        private readonly ExportadorPrueba _exportadorPrueba;
        private readonly ServicioVideojuegos _servicio;

        public ServicioVideojuegosTests()
        {
            _exportadorPrueba = new ExportadorPrueba();
            _servicio = new ServicioVideojuegos(DatosPrueba.GestorPoblado(), _exportadorPrueba);
        }

        [Fact]
        public void Constructor_DependenciasValidasYNulas_AsignaPropiedadesOLanzaArgumentNullException()
        {
            // Assert dependencias válidas
            Assert.NotNull(_servicio.Gestor);
            Assert.Same(_exportadorPrueba, _servicio.Exportador);
            Assert.Empty(_servicio.Usuarios);

            // Assert dependencias nulas
            Assert.Throws<ArgumentNullException>(() =>
                new ServicioVideojuegos(null!, _exportadorPrueba));
            Assert.Throws<ArgumentNullException>(() =>
                new ServicioVideojuegos(DatosPrueba.GestorPoblado(), null!));
        }

        [Fact]
        public void RegistrarYContarUsuarios_NuevoUsuario_IncrementaConteoYRetornaUsuario()
        {
            // Act
            var usuario = _servicio.RegistrarUsuario("Ana");

            // Assert
            Assert.Equal("Ana", usuario.Nombre);
            Assert.Equal(1, _servicio.ContarUsuarios());
        }

        [Fact]
        public void BuscarUsuario_ExistenteIgnorandoMayusculasYNoExistente_RetornaUsuarioONull()
        {
            // Arrange
            _servicio.RegistrarUsuario("Ana");

            // Act
            var encontrado = _servicio.BuscarUsuario("ANA");
            var noEncontrado = _servicio.BuscarUsuario("Pedro");

            // Assert
            Assert.NotNull(encontrado);
            Assert.Equal("Ana", encontrado!.Nombre);
            Assert.Null(noEncontrado);
        }

        [Fact]
        public void EliminarUsuario_ExistenteYNoExistente_RetornaBooleanoYActualizaConteo()
        {
            // Arrange
            _servicio.RegistrarUsuario("Ana");

            // Act & Assert
            Assert.True(_servicio.EliminarUsuario("Ana"));
            Assert.Equal(0, _servicio.ContarUsuarios());
            Assert.False(_servicio.EliminarUsuario("Ana"));
        }

        [Fact]
        public void OrdenarCatalogo_QuickMergeYDesconocido_OrdenaCatalogoOLanzaArgumentException()
        {
            // Act & Assert con quick
            _servicio.OrdenarCatalogo("quick");
            Assert.Equal("Tetris", _servicio.Gestor.JuegosDisponibles[0].Titulo);

            // Act & Assert con merge (reiniciando catálogo desordenado)
            var servicioMerge = new ServicioVideojuegos(DatosPrueba.GestorPoblado(), _exportadorPrueba);
            servicioMerge.OrdenarCatalogo("merge");
            Assert.Equal("Tetris", servicioMerge.Gestor.JuegosDisponibles[0].Titulo);

            // Act & Assert con algoritmo inválido
            Assert.Throws<ArgumentException>(() => _servicio.OrdenarCatalogo("burbuja"));
        }

        [Fact]
        public void OrdenarColeccionYCalcularHoras_VariosJuegos_OrdenaPorHorasYRetornaSuma()
        {
            // Arrange
            var usuario = _servicio.RegistrarUsuario("Ana");
            usuario.CrearColeccion("RPGs");
            usuario.AgregarJuegoAColeccion("RPGs", new Videojuego("Hades", "Supergiant", 25));
            usuario.AgregarJuegoAColeccion("RPGs", new Videojuego("Celeste", "Extremely OK Games", 8));

            // Act
            int totalHoras = _servicio.OrdenarColeccionYCalcularHoras(usuario, "RPGs");
            var coleccionOrdenada = usuario.ObtenerColeccion("RPGs");

            // Assert
            Assert.Equal(33, totalHoras);
            Assert.Equal("Celeste", coleccionOrdenada[0].Titulo);
        }

        [Fact]
        public void ExportarColecciones_UsuarioYRuta_DelegaUnaSolaVezEnExportador()
        {
            // Arrange
            var usuario = DatosPrueba.UsuarioConColecciones();
            string ruta = "salida_prueba.txt";

            // Act
            _servicio.ExportarColecciones(usuario, ruta);

            // Assert
            Assert.Equal(1, _exportadorPrueba.VecesLlamado);
            Assert.Same(usuario, _exportadorPrueba.UltimoUsuario);
            Assert.Equal(ruta, _exportadorPrueba.UltimaRuta);
        }
    }
}