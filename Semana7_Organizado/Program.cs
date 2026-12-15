using Semana7_Organizado.Modelo.Servicios;
using Semana7_Organizado.Modelos;

namespace NamespaceSemana7_Organizado
{
     class Program
{
    static void Main()
    {
            List<Libro> libros = new List<Libro>
            {
                new Libro("El Principito", 96),
                new Libro("Cien Años de Soledad", 417),
                new Libro("Don Quijote de la Mancha", 863)
            };
           
            Console.WriteLine("Total: " + Inventario.totalPaginas(libros));
            Console.WriteLine("Libro más largo: " + Inventario.MasLargo(libros).Titulo);


            
        }
}
}
