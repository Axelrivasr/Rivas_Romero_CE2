using System.Text;
using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Servicios
{
    public class ExportadorTxt : IExportador
    {
        public void ExportarATxt(Usuario usuario, string rutaArchivo)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new ArgumentException("La ruta del archivo no puede estar vacía.", nameof(rutaArchivo));
            }

            using var writer = new StreamWriter(rutaArchivo, append: false, Encoding.UTF8);
            writer.WriteLine($"Jugador: {usuario.Nombre}");
            writer.WriteLine($"Fecha de exportación: {DateTime.Now:dd/MM/yyyy HH:mm}");
            writer.WriteLine(new string('=', 45));

            foreach (var coleccion in usuario.Colecciones)
            {
                int totalHoras = coleccion.Value.Sum(j => j.HorasJuego);
                writer.WriteLine($"\nColección: {coleccion.Key}");

                foreach (var juego in coleccion.Value)
                {
                    writer.WriteLine($"  - {juego}");
                }

                writer.WriteLine($"Total de horas de la colección: {totalHoras} h");
            }
        }
    }
}