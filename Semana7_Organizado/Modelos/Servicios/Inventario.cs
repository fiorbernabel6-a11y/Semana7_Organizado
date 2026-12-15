using Semana7_Organizado.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Semana7_Organizado.Modelo.Servicios
{
    static class Inventario
    {
        public static int totalPaginas(List<Libro> libros)
        {
            int total = 0;
            foreach (var libro in libros)
            {
                total += total + libro.Paginas;
            }
            return total;

        }
        public static Libro MasLargo(List<Libro> libros)
        {
            Libro Largo = libros[0];
            foreach (var Libro in libros)
            {
                if (Libro.Paginas > Largo.Paginas)
                {
                    Largo = Libro;
                }
            }
            return Largo;
        }

    }
}
