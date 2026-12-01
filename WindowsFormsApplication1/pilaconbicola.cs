using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApplication1
{
    public class PilaConBicola<T>
    {
        private Bicola<T> bcola;

        public PilaConBicola()
        {
            bcola = new Bicola<T>();
        }

        public bool Apilar(T dato)
        {
            return bcola.InsertarFrente(dato);
        }

        public T Desapilar()
        {
            return bcola.ExtraerFrente();
        }

        public T[] Recorrer()
        {
            return bcola.Recorrer();
        }

        public T[] RecorrerInverso()
        {
            return bcola.RecorrerInverso();
        }

        public T Tope()
        {
            return bcola.Frente();
        }

        public bool Vacia()
        {
            return bcola.Vacia();
        }

        public int Tamano()
        {
            return bcola.Tamano();
        }
    }
}

