using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Gestores
{
    public class GestorVideojuegos : IGestorVideojuegos
    {
        public List<Videojuego> JuegosDisponibles { get; private set; }

        public GestorVideojuegos()
        {
            JuegosDisponibles = new List<Videojuego>();
        }

        public void AgregarJuego(Videojuego juego)
        {
            if (juego == null) return;

            bool existe = JuegosDisponibles.Any(j =>
                j.Titulo.Equals(juego.Titulo, StringComparison.OrdinalIgnoreCase));

            if (!existe)
            {
                JuegosDisponibles.Add(juego);
            }
        }

        public bool EliminarJuego(Videojuego juego)
        {
            if (juego == null) return false;

            var encontrado = JuegosDisponibles.FirstOrDefault(j =>
                ReferenceEquals(j, juego) ||
                j.Titulo.Equals(juego.Titulo, StringComparison.OrdinalIgnoreCase));

            if (encontrado == null) return false;

            return JuegosDisponibles.Remove(encontrado);
        }

        public bool EliminarPorIndice(int indice)
        {
            if (indice < 0 || indice >= JuegosDisponibles.Count)
            {
                return false;
            }

            JuegosDisponibles.RemoveAt(indice);
            return true;
        }

        public List<Videojuego> BuscarPorTitulo(string texto)
        {
            if (texto == null)
            {
                return new List<Videojuego>();
            }

            return JuegosDisponibles
                .Where(j => j.Titulo.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void LimpiarCatalogo()
        {
            JuegosDisponibles.Clear();
        }

        public void QuickSort(List<Videojuego> lista)
        {
            throw new NotImplementedException();
        }

        public List<Videojuego> MergeSort(List<Videojuego> lista)
        {
            throw new NotImplementedException();
        }

        public int BusquedaBinaria(string titulo)
        {
            throw new NotImplementedException();
        }
    }
}