using System;
using System.Collections.Generic;
using System.Text;

namespace PruebaMoviles.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Editorial { get; set; } = string.Empty;
        public int AnioPublicacion { get; set; }
        public int Paginas { get; set; }
        public double Precio { get; set; }
        public string Autor { get; set; } = string.Empty;
    }
}
