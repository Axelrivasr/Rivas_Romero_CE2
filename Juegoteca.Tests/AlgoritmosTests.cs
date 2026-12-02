using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests
{
    public class AlgoritmosTests
    {
        private readonly GestorVideojuegos _gestor;

        public AlgoritmosTests()
        {
            _gestor = DatosPrueba.GestorPoblado();
        }

        [Fact]
        public void QuickSort_CatalogoPoblado_OrdenaEnElLugarDeMenorAMayor()
        {
            // Arrange
            var lista = _gestor.JuegosDisponibles;

            // Act
            _gestor.QuickSort(lista);

            // Assert
            Assert.Equal("Tetris", lista[0].Titulo);
            Assert.Equal("Zelda: BOTW", lista[^1].Titulo);
            for (int i = 0; i < lista.Count - 1; i++)
            {
                Assert.True(lista[i].HorasJuego <= lista[i + 1].HorasJuego);
            }
        }

        [Fact]
        public void MergeSort_CatalogoPoblado_RetornaNuevaListaOrdenadaSinAlterarOriginal()
        {
            // Arrange
            var original = _gestor.JuegosDisponibles;
            string primeroOriginal = original[0].Titulo;

            // Act
            var ordenada = _gestor.MergeSort(original);

            // Assert
            Assert.NotSame(original, ordenada);
            Assert.Equal(primeroOriginal, original[0].Titulo);
            Assert.Equal("Tetris", ordenada[0].Titulo);
            Assert.Equal("Zelda: BOTW", ordenada[^1].Titulo);
        }

        [Fact]
        public void Ordenamiento_CasosLimite_NoLanzaExcepcionYMantieneOrden()
        {
            // Arrange
            var vacia = new List<Videojuego>();
            var unElemento = new List<Videojuego> { new Videojuego("Hades", "Supergiant", 25) };
            var repetidas = new List<Videojuego>
            {
                new Videojuego("Juego A", "Estudio", 20),
                new Videojuego("Juego B", "Estudio", 10),
                new Videojuego("Juego C", "Estudio", 20)
            };

            // Act
            _gestor.QuickSort(vacia);
            _gestor.QuickSort(unElemento);
            _gestor.QuickSort(repetidas);

            var mergeVacia = _gestor.MergeSort(new List<Videojuego>());
            var mergeUno = _gestor.MergeSort(unElemento);
            var mergeRepetidas = _gestor.MergeSort(repetidas);

            // Assert
            Assert.Empty(vacia);
            Assert.Empty(mergeVacia);
            Assert.Single(unElemento);
            Assert.Single(mergeUno);
            Assert.Equal(10, repetidas[0].HorasJuego);
            Assert.Equal(20, repetidas[1].HorasJuego);
            Assert.Equal(20, repetidas[2].HorasJuego);
            Assert.Equal(10, mergeRepetidas[0].HorasJuego);
        }

        [Fact]
        public void BusquedaBinaria_TituloExistente_RetornaIndiceValidoIgnorandoMayusculas()
        {
            // Act
            int indiceHades = _gestor.BusquedaBinaria("Hades");
            int indicePortal = _gestor.BusquedaBinaria("PORTAL 2");

            // Assert
            Assert.True(indiceHades >= 0);
            Assert.True(indicePortal >= 0);
        }

        [Fact]
        public void BusquedaBinaria_TituloNoExistenteOCatalogoVacio_RetornaMenosUno()
        {
            // Arrange
            var gestorVacio = new GestorVideojuegos();

            // Act & Assert
            Assert.Equal(-1, _gestor.BusquedaBinaria("Juego Inexistente"));
            Assert.Equal(-1, gestorVacio.BusquedaBinaria("Hades"));
        }

        [Fact]
        public void BusquedaBinaria_DespuesDeBuscar_NoAlteraOrdenOriginal()
        {
            // Arrange
            var ordenOriginal = _gestor.JuegosDisponibles.Select(j => j.Titulo).ToList();

            // Act
            _gestor.BusquedaBinaria("Hades");
            var ordenPosterior = _gestor.JuegosDisponibles.Select(j => j.Titulo).ToList();

            // Assert
            Assert.Equal(ordenOriginal, ordenPosterior);
        }
    }
}