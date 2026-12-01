using System;
using System.Drawing;

namespace WindowsFormsApplication1
{
    public class Pagina
    {
        public int Numero { get; set; }
        public Image Imagen { get; set; }
        public string Descripcion { get; set; }

        public Pagina()
        {
            Numero = 0;
            Imagen = null;
            Descripcion = string.Empty;
        }

        public Pagina(int numero, Image imagen, string descripcion)
        {
            Numero = numero;
            Imagen = imagen;
            Descripcion = descripcion;
        }
    }
}