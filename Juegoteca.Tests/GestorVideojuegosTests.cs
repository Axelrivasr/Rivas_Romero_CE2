using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests
{
    public class GestorVideojuegosTests
    {
        private readonly GestorVideojuegos _gestor;

        public GestorVideojuegosTests()
        {
            _gestor = DatosPrueba.GestorPoblado();
        }

        [Fact]
        public void Constructor_InstanciaNueva_CatalogoVacioEIndependiente()
        {
            var gestor1 = new GestorVideojuegos();
            var gestor2 = new GestorVideojuegos();

            Assert.NotNull(gestor1.JuegosDisponibles);
            Assert.Empty(gestor1.JuegosDisponibles);
            Assert.NotSame(gestor1.JuegosDisponibles, gestor2.JuegosDisponibles);
        }

        [Fact]
        public void AgregarJuego_NuevoYDuplicado_AgregaSinDuplicar()
        {
            var nuevo = new Videojuego("Elden Ring", "FromSoftware", 90);

            _gestor.AgregarJuego(nuevo);
            _gestor.AgregarJuego(nuevo);

            Assert.Equal(9, _gestor.JuegosDisponibles.Count);
        }

        [Fact]
        public void EliminarJuegoYPorIndice_ValidosEInvalidos_RetornaBooleanoCorrecto()
        {
            var celeste = _gestor.JuegosDisponibles[0];

            Assert.True(_gestor.EliminarJuego(celeste));
            Assert.Equal(7, _gestor.JuegosDisponibles.Count);

            Assert.True(_gestor.EliminarPorIndice(0));
            Assert.Equal(6, _gestor.JuegosDisponibles.Count);

            Assert.False(_gestor.EliminarJuego(new Videojuego("Inexistente", "Estudio", 10)));
            Assert.False(_gestor.EliminarPorIndice(-1));
            Assert.False(_gestor.EliminarPorIndice(99));
            Assert.Equal(6, _gestor.JuegosDisponibles.Count);
        }

        [Fact]
        public void BuscarPorTitulo_CoincidenciaParcialYSinCoincidencia_RetornaResultadosEsperados()
        {
            var encontrados = _gestor.BuscarPorTitulo("KNIGHT");
            var vacio = _gestor.BuscarPorTitulo("xyz");

            Assert.Single(encontrados);
            Assert.Equal("Hollow Knight", encontrados[0].Titulo);
            Assert.Empty(vacio);
        }

        [Fact]
        public void LimpiarCatalogo_CatalogoPoblado_DejaListaVacia()
        {
            _gestor.LimpiarCatalogo();

            Assert.Empty(_gestor.JuegosDisponibles);
        }

        [Fact]
        public void Operaciones_CatalogoVacio_NoLanzanExcepcion()
        {
            var gestorVacio = new GestorVideojuegos();

            Assert.Empty(gestorVacio.BuscarPorTitulo("Hades"));
            Assert.False(gestorVacio.EliminarJuego(new Videojuego("Hades", "Supergiant", 25)));
            Assert.False(gestorVacio.EliminarPorIndice(0));
        }
    }
}