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
            if (lista == null || lista.Count <= 1) return;
            QuickSortRecursivo(lista, 0, lista.Count - 1);
        }

        private void QuickSortRecursivo(List<Videojuego> lista, int izquierda, int derecha)
        {
            if (izquierda >= derecha) return;

            int pivoteIndex = Particionar(lista, izquierda, derecha);
            QuickSortRecursivo(lista, izquierda, pivoteIndex - 1);
            QuickSortRecursivo(lista, pivoteIndex + 1, derecha);
        }

        private int Particionar(List<Videojuego> lista, int izquierda, int derecha)
        {
            int pivoteHoras = lista[derecha].HorasJuego;
            int i = izquierda - 1;

            for (int j = izquierda; j < derecha; j++)
            {
                if (lista[j].HorasJuego <= pivoteHoras)
                {
                    i++;
                    (lista[i], lista[j]) = (lista[j], lista[i]);
                }
            }

            (lista[i + 1], lista[derecha]) = (lista[derecha], lista[i + 1]);
            return i + 1;
        }

        public List<Videojuego> MergeSort(List<Videojuego> lista)
        {
            if (lista == null) return new List<Videojuego>();
            if (lista.Count <= 1) return new List<Videojuego>(lista);

            int medio = lista.Count / 2;
            var izquierda = MergeSort(lista.GetRange(0, medio));
            var derecha = MergeSort(lista.GetRange(medio, lista.Count - medio));

            return Mezclar(izquierda, derecha);
        }

        private List<Videojuego> Mezclar(List<Videojuego> izquierda, List<Videojuego> derecha)
        {
            var resultado = new List<Videojuego>(izquierda.Count + derecha.Count);
            int i = 0, j = 0;

            while (i < izquierda.Count && j < derecha.Count)
            {
                if (izquierda[i].HorasJuego <= derecha[j].HorasJuego)
                {
                    resultado.Add(izquierda[i]);
                    i++;
                }
                else
                {
                    resultado.Add(derecha[j]);
                    j++;
                }
            }

            while (i < izquierda.Count)
            {
                resultado.Add(izquierda[i]);
                i++;
            }

            while (j < derecha.Count)
            {
                resultado.Add(derecha[j]);
                j++;
            }

            return resultado;
        }

        public int BusquedaBinaria(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo) || JuegosDisponibles.Count == 0)
            {
                return -1;
            }

            var copiaOrdenada = ObtenerCopiaOrdenadaPorTitulo();

            int inicio = 0;
            int fin = copiaOrdenada.Count - 1;

            while (inicio <= fin)
            {
                int medio = inicio + (fin - inicio) / 2;
                int comparacion = string.Compare(
                    copiaOrdenada[medio].Titulo,
                    titulo,
                    StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                {
                    return medio;
                }

                if (comparacion < 0)
                {
                    inicio = medio + 1;
                }
                else
                {
                    fin = medio - 1;
                }
            }

            return -1;
        }

        public List<Videojuego> ObtenerCopiaOrdenadaPorTitulo()
        {
            var copia = new List<Videojuego>(JuegosDisponibles);
            for (int i = 1; i < copia.Count; i++)
            {
                var actual = copia[i];
                int j = i - 1;
                while (j >= 0 && string.Compare(copia[j].Titulo, actual.Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    copia[j + 1] = copia[j];
                    j--;
                }
                copia[j + 1] = actual;
            }
            return copia;
        }
    }
}