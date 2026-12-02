using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;

namespace Juegoteca.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var gestor = new GestorVideojuegos();
            var exportador = new ExportadorTxt();
            var servicio = new ServicioVideojuegos(gestor, exportador);

            // Cargar los 8 juegos de ejemplo
            gestor.AgregarJuego(new Videojuego("Celeste", "Extremely OK Games", 8));
            gestor.AgregarJuego(new Videojuego("Hollow Knight", "Team Cherry", 40));
            gestor.AgregarJuego(new Videojuego("Minecraft", "Mojang", 100));
            gestor.AgregarJuego(new Videojuego("Tetris", "Alexey Pajitnov", 5));
            gestor.AgregarJuego(new Videojuego("Portal 2", "Valve", 10));
            gestor.AgregarJuego(new Videojuego("Stardew Valley", "ConcernedApe", 60));
            gestor.AgregarJuego(new Videojuego("Hades", "Supergiant", 25));
            gestor.AgregarJuego(new Videojuego("Zelda: BOTW", "Nintendo", 120));

            Console.WriteLine("Bienvenido al Sistema de Gestión de Videojuegos\n");
            Console.WriteLine("REGISTRO DE USUARIO");

            string nombreUsuario;
            do
            {
                Console.Write("Ingrese su nombre de usuario: ");
                nombreUsuario = Console.ReadLine()?.Trim() ?? string.Empty;
            } while (string.IsNullOrWhiteSpace(nombreUsuario));

            Usuario usuario = servicio.RegistrarUsuario(nombreUsuario);
            Console.WriteLine($"Usuario '{usuario.Nombre}' registrado. ¡Bienvenido/a, {usuario.Nombre}!");

            string coleccionActual;
            do
            {
                Console.Write("Nombre de su primera colección: ");
                coleccionActual = Console.ReadLine()?.Trim() ?? string.Empty;
            } while (string.IsNullOrWhiteSpace(coleccionActual));

            usuario.CrearColeccion(coleccionActual);
            Console.WriteLine($"Colección '{coleccionActual}' creada exitosamente.");

            int opcion = 0;
            while (opcion != 8)
            {
                int cantidadActual = usuario.ObtenerColeccion(coleccionActual).Count;

                Console.WriteLine("\n==========================================");
                Console.WriteLine("MENÚ PRINCIPAL");
                Console.WriteLine($"Colección actual: '{coleccionActual}' ({cantidadActual} juegos)");
                Console.WriteLine("1. Mostrar juegos disponibles");
                Console.WriteLine("2. Ordenar colección (QuickSort o MergeSort)");
                Console.WriteLine("3. Búsqueda binaria en catálogo");
                Console.WriteLine("4. Crear nueva colección");
                Console.WriteLine("5. Cambiar de colección actual");
                Console.WriteLine("6. Ver mis colecciones");
                Console.WriteLine("7. Exportar mis colecciones a .txt");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Ingrese un número del 1 al 8.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        MostrarYAgregarJuegos(gestor, usuario, coleccionActual);
                        break;

                    case 2:
                        OrdenarColeccionActual(gestor, servicio, usuario, coleccionActual);
                        break;

                    case 3:
                        BuscarYAgregarBinaria(gestor, usuario, coleccionActual);
                        break;

                    case 4:
                        CrearNuevaColeccion(usuario);
                        break;

                    case 5:
                        coleccionActual = CambiarColeccionActual(usuario, coleccionActual);
                        break;

                    case 6:
                        usuario.MostrarColecciones();
                        break;

                    case 7:
                        ExportarATxt(servicio, usuario);
                        break;

                    case 8:
                        Console.WriteLine("Saliendo del sistema. ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("Opción fuera de rango. Seleccione del 1 al 8.");
                        break;
                }
            }
        }

        private static void MostrarYAgregarJuegos(GestorVideojuegos gestor, Usuario usuario, string coleccionActual)
        {
            Console.WriteLine("\n--- Catálogo de juegos disponibles ---");
            for (int i = 0; i < gestor.JuegosDisponibles.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gestor.JuegosDisponibles[i]}");
            }
            Console.WriteLine("0. Volver al menú");
            Console.Write("Seleccione el número del juego para agregarlo a su colección actual: ");

            if (!int.TryParse(Console.ReadLine(), out int seleccion) || seleccion < 0 || seleccion > gestor.JuegosDisponibles.Count)
            {
                Console.WriteLine("Selección inválida.");
                return;
            }

            if (seleccion == 0) return;

            var juegoElegido = gestor.JuegosDisponibles[seleccion - 1];
            usuario.AgregarJuegoAColeccion(coleccionActual, juegoElegido);
            Console.WriteLine($"'{juegoElegido.Titulo}' agregado a '{coleccionActual}'.");
        }

        private static void OrdenarColeccionActual(GestorVideojuegos gestor, ServicioVideojuegos servicio, Usuario usuario, string coleccionActual)
        {
            var lista = usuario.ObtenerColeccion(coleccionActual);
            if (lista.Count == 0)
            {
                Console.WriteLine("La colección actual está vacía (0 horas).");
                return;
            }

            Console.WriteLine("\nSeleccione el algoritmo de ordenamiento:");
            Console.WriteLine("1. QuickSort");
            Console.WriteLine("2. MergeSort");
            Console.Write("Opción: ");

            if (!int.TryParse(Console.ReadLine(), out int tipo) || (tipo != 1 && tipo != 2))
            {
                Console.WriteLine("Opción de algoritmo inválida.");
                return;
            }

            int totalHoras;
            if (tipo == 1)
            {
                totalHoras = servicio.OrdenarColeccionYCalcularHoras(usuario, coleccionActual);
                Console.WriteLine("Colección ordenada con QuickSort.");
            }
            else
            {
                var ordenada = gestor.MergeSort(lista);
                lista.Clear();
                lista.AddRange(ordenada);
                totalHoras = lista.Sum(j => j.HorasJuego);
                Console.WriteLine("Colección ordenada con MergeSort.");
            }

            foreach (var juego in lista)
            {
                Console.WriteLine($"  - {juego}");
            }
            Console.WriteLine($"Total de horas de juego en '{coleccionActual}': {totalHoras} h");
        }

        private static void BuscarYAgregarBinaria(GestorVideojuegos gestor, Usuario usuario, string coleccionActual)
        {
            Console.Write("\nIngrese el título exacto a buscar: ");
            string titulo = Console.ReadLine()?.Trim() ?? string.Empty;

            int indiceEnCopiaOrdenada = gestor.BusquedaBinaria(titulo);

            if (indiceEnCopiaOrdenada < 0)
            {
                Console.WriteLine("No hay coincidencias en el catálogo.");
                return;
            }

            // Se usa la misma copia ordenada por título que emplea BusquedaBinaria
            var copiaOrdenada = gestor.ObtenerCopiaOrdenadaPorTitulo();
            var juegoEncontrado = copiaOrdenada[indiceEnCopiaOrdenada];

            Console.WriteLine("\nCoincidencia encontrada:");
            Console.WriteLine($"1. {juegoEncontrado}");
            Console.WriteLine("0. Cancelar");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out int opcionAgregar) || (opcionAgregar != 0 && opcionAgregar != 1))
            {
                Console.WriteLine("Selección inválida.");
                return;
            }

            if (opcionAgregar == 1)
            {
                usuario.AgregarJuegoAColeccion(coleccionActual, juegoEncontrado);
                Console.WriteLine($"'{juegoEncontrado.Titulo}' agregado a '{coleccionActual}'.");
            }
        }

        private static void CrearNuevaColeccion(Usuario usuario)
        {
            Console.Write("\nIngrese el nombre de la nueva colección: ");
            string nombre = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre de la colección no puede estar vacío.");
                return;
            }

            try
            {
                usuario.CrearColeccion(nombre);
                Console.WriteLine($"Colección '{nombre}' creada exitosamente.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static string CambiarColeccionActual(Usuario usuario, string coleccionActual)
        {
            Console.WriteLine("\nColecciones disponibles:");
            foreach (var clave in usuario.Colecciones.Keys)
            {
                Console.WriteLine($"  - {clave}");
            }

            Console.Write("Ingrese el nombre de la colección a seleccionar: ");
            string destino = Console.ReadLine()?.Trim() ?? string.Empty;

            if (usuario.Colecciones.ContainsKey(destino))
            {
                // Recuperar la clave exacta almacenada
                string claveReal = usuario.Colecciones.Keys.First(k =>
                    k.Equals(destino, StringComparison.OrdinalIgnoreCase));
                Console.WriteLine($"Colección actual cambiada a '{claveReal}'.");
                return claveReal;
            }

            Console.WriteLine($"La colección '{destino}' no existe.");
            return coleccionActual;
        }

        private static void ExportarATxt(ServicioVideojuegos servicio, Usuario usuario)
        {
            Console.Write("\nIngrese la ruta o nombre del archivo (Enter para 'mis_colecciones.txt'): ");
            string ruta = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(ruta))
            {
                ruta = "mis_colecciones.txt";
            }

            servicio.ExportarColecciones(usuario, ruta);
            Console.WriteLine($"Colecciones exportadas exitosamente en '{Path.GetFullPath(ruta)}'.");
        }
    }
}