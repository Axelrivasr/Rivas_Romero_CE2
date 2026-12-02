using Juegoteca.Biblioteca.Interfaces;

namespace Juegoteca.Biblioteca.Modelos
{
    public class Videojuego : IVideojuego
    {
        public string Titulo { get; private set; }
        public string Estudio { get; private set; }
        public int HorasJuego { get; private set; }

        public Videojuego(string titulo, string estudio, int horasJuego)
        {
            if (horasJuego <= 0)
            {
                throw new ArgumentException("Las horas de juego deben ser mayores a 0.", nameof(horasJuego));
            }

            Titulo = titulo;
            Estudio = estudio;
            HorasJuego = horasJuego;
        }

        public override string ToString()
        {
            return $"{Titulo} - {Estudio} ({HorasJuego} h)";
        }
    }
}