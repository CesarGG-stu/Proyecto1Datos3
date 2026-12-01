using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApplication1
{
    public class ColaConBicola<T>
    {
        private Bicola<T> bcola;

        public ColaConBicola()
        {
            bcola = new Bicola<T>();
        }

        public bool Encolar(T dato)
        {
            return bcola.InsertarFinal(dato);
        }

        public T Desencolar()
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

        public T Frente()
        {
            return bcola.Frente();
        }

        public T Fondo()
        {
            return bcola.Final();
        }

        public bool Vacia()
        {
            return bcola.Vacia();
        }

        public int Tamano()
        {
            return bcola.Tamano();
        }

        public void Limpiar()
        {
            bcola.Limpiar();
        }
    }
}