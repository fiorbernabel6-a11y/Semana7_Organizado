using System;
using System.Collections.Generic;
using System.Text;

namespace Semana7_Organizado.Modelos;

 class Libro
{
    private string titulo;
    public string Titulo
    {
        get { return titulo; }
        set { if (value != "") titulo = value; }
  
}
    private int paginas;

    public int Paginas {
        get { return paginas; }
    set { if (value > 0) paginas = value; } }

    public Libro(string titulo, int paginas)
    {
        Titulo = titulo;
        Paginas = paginas;
    }
}
