namespace Juegoteca.Biblioteca.Modelos
{
    public class Usuario
    {
        public string Nombre { get; private set; }
        public Dictionary<string, List<Videojuego>> Colecciones { get; private set; }

        public Usuario(string nombre)
        {
            Nombre = nombre;
            Colecciones = new Dictionary<string, List<Videojuego>>(StringComparer.OrdinalIgnoreCase);
        }

        public void CrearColeccion(string nombre)
        {
            if (Colecciones.ContainsKey(nombre))
            {
                throw new InvalidOperationException($"La colección '{nombre}' ya existe.");
            }

            Colecciones[nombre] = new List<Videojuego>();
        }

        public void AgregarJuegoAColeccion(string nombre, Videojuego juego)
        {
            if (!Colecciones.ContainsKey(nombre))
            {
                throw new KeyNotFoundException($"La colección '{nombre}' no existe.");
            }

            if (juego == null) return;

            bool yaExiste = Colecciones[nombre].Any(j =>
                j.Titulo.Equals(juego.Titulo, StringComparison.OrdinalIgnoreCase));

            if (!yaExiste)
            {
                Colecciones[nombre].Add(juego);
            }
        }

        public bool EliminarColeccion(string nombre)
        {
            return Colecciones.Remove(nombre);
        }

        public List<Videojuego> ObtenerColeccion(string nombre)
        {
            if (!Colecciones.ContainsKey(nombre))
            {
                throw new KeyNotFoundException($"La colección '{nombre}' no existe.");
            }

            return Colecciones[nombre];
        }

        public int ContarJuegos()
        {
            return Colecciones.Values.Sum(lista => lista.Count);
        }

        public void MostrarColecciones()
        {
            if (Colecciones.Count == 0)
            {
                Console.WriteLine("No tienes colecciones registradas.");
                return;
            }

            foreach (var coleccion in Colecciones)
            {
                Console.WriteLine($"\nColección: {coleccion.Key} ({coleccion.Value.Count} juegos)");
                if (coleccion.Value.Count == 0)
                {
                    Console.WriteLine("  (Vacía)");
                }
                else
                {
                    foreach (var juego in coleccion.Value)
                    {
                        Console.WriteLine($"  - {juego}");
                    }
                }
            }
        }
    }
}