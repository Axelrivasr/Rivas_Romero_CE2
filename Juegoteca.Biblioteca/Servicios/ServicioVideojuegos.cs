using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Servicios
{
    public class ServicioVideojuegos
    {
        public IGestorVideojuegos Gestor { get; private set; }
        public IExportador Exportador { get; private set; }
        public List<Usuario> Usuarios { get; private set; }

        public ServicioVideojuegos(IGestorVideojuegos gestor, IExportador exportador)
        {
            Gestor = gestor ?? throw new ArgumentNullException(nameof(gestor));
            Exportador = exportador ?? throw new ArgumentNullException(nameof(exportador));
            Usuarios = new List<Usuario>();
        }

        public Usuario RegistrarUsuario(string nombre)
        {
            var usuario = new Usuario(nombre);
            Usuarios.Add(usuario);
            return usuario;
        }

        public Usuario? BuscarUsuario(string nombre)
        {
            return Usuarios.FirstOrDefault(u =>
                u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public bool EliminarUsuario(string nombre)
        {
            var usuario = BuscarUsuario(nombre);
            if (usuario == null) return false;

            return Usuarios.Remove(usuario);
        }

        public int ContarUsuarios()
        {
            return Usuarios.Count;
        }

        public void OrdenarCatalogo(string algoritmo)
        {
            if (string.IsNullOrWhiteSpace(algoritmo))
            {
                throw new ArgumentException("Debe especificar un algoritmo válido ('quick' o 'merge').", nameof(algoritmo));
            }

            switch (algoritmo.Trim().ToLowerInvariant())
            {
                case "quick":
                    Gestor.QuickSort(Gestor.JuegosDisponibles);
                    Console.WriteLine("Catálogo ordenado correctamente con QuickSort.");
                    break;

                case "merge":
                    var ordenados = Gestor.MergeSort(Gestor.JuegosDisponibles);
                    Gestor.JuegosDisponibles.Clear();
                    Gestor.JuegosDisponibles.AddRange(ordenados);
                    Console.WriteLine("Catálogo ordenado correctamente con MergeSort.");
                    break;

                default:
                    throw new ArgumentException($"Algoritmo '{algoritmo}' no reconocido. Use 'quick' o 'merge'.", nameof(algoritmo));
            }
        }

        public int OrdenarColeccionYCalcularHoras(Usuario usuario, string coleccion)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            var lista = usuario.ObtenerColeccion(coleccion);
            Gestor.QuickSort(lista);
            return lista.Sum(j => j.HorasJuego);
        }

        public void ExportarColecciones(Usuario usuario, string ruta)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            Exportador.ExportarATxt(usuario, ruta);
        }
    }
}