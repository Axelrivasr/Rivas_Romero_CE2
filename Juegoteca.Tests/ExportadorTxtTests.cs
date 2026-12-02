using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests
{
    public class ExportadorTxtTests : IDisposable
    {
        private readonly string _rutaTemporal;
        private readonly ExportadorTxt _exportador;

        public ExportadorTxtTests()
        {
            _rutaTemporal = Path.Combine(Path.GetTempPath(), $"juegoteca_{Guid.NewGuid()}.txt");
            _exportador = new ExportadorTxt();
        }

        public void Dispose()
        {
            if (File.Exists(_rutaTemporal))
            {
                File.Delete(_rutaTemporal);
            }
        }

        [Fact]
        public void ExportarATxt_UsuarioConColecciones_CreaArchivoEnRuta()
        {
            // Arrange
            var usuario = DatosPrueba.UsuarioConColecciones();

            // Act
            _exportador.ExportarATxt(usuario, _rutaTemporal);

            // Assert
            Assert.True(File.Exists(_rutaTemporal));
        }

        [Fact]
        public void ExportarATxt_UsuarioConColecciones_EscribeContenidoCompleto()
        {
            // Arrange
            var usuario = DatosPrueba.UsuarioConColecciones();

            // Act
            _exportador.ExportarATxt(usuario, _rutaTemporal);
            string contenido = File.ReadAllText(_rutaTemporal);

            // Assert
            Assert.Contains("Ana", contenido);
            Assert.Contains("Pendientes", contenido);
            Assert.Contains("Celeste", contenido);
            Assert.Contains("8 h", contenido);
        }

        [Fact]
        public void ExportarATxt_UsuarioSinColecciones_CreaSoloEncabezadoSinExcepcion()
        {
            // Arrange
            var usuarioSinColecciones = new Usuario("Carlos");

            // Act
            _exportador.ExportarATxt(usuarioSinColecciones, _rutaTemporal);
            string contenido = File.ReadAllText(_rutaTemporal);

            // Assert
            Assert.True(File.Exists(_rutaTemporal));
            Assert.Contains("Carlos", contenido);
            Assert.DoesNotContain("Colección:", contenido);
        }

        [Fact]
        public void ExportarATxt_ExportarDosVecesMismaRuta_SobrescribeArchivo()
        {
            // Arrange
            var usuario1 = new Usuario("PrimerUsuario");
            var usuario2 = new Usuario("SegundoUsuario");

            // Act
            _exportador.ExportarATxt(usuario1, _rutaTemporal);
            _exportador.ExportarATxt(usuario2, _rutaTemporal);
            string contenido = File.ReadAllText(_rutaTemporal);

            // Assert
            Assert.DoesNotContain("PrimerUsuario", contenido);
            Assert.Contains("SegundoUsuario", contenido);
        }
    }
}