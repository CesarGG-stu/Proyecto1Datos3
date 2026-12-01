using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WindowsFormsApplication1
{
    public class Bicola<T>
    {
        private class Nodo
        {
            public T Dato { get; set; }
            public Nodo Ant { get; set; }
            public Nodo Sig { get; set; }

            public Nodo(T dato)
            {
                Dato = dato;
                Ant = null;
                Sig = null;
            }
        }

        private Nodo frente;
        private Nodo final;
        private int contador;

        public Bicola()
        {
            frente = null;
            final = null;
            contador = 0;
        }

        public bool Vacia()
        {
            return contador == 0;
        }

        public int Tamano()
        {
            return contador;
        }
      
        public int Cantidad
        {
            get { return contador; }
        }

        public bool InsertarFinal(T dato)
        {
            Nodo nuevoNodo = new Nodo(dato);

            if (Vacia())
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Sig = nuevoNodo;
                nuevoNodo.Ant = final;
                final = nuevoNodo;
            }

            contador++;
            return true;
        }

        public bool InsertarFrente(T dato)
        {
            Nodo nuevoNodo = new Nodo(dato);

            if (Vacia())
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                nuevoNodo.Sig = frente;
                frente.Ant = nuevoNodo;
                frente = nuevoNodo;
            }

            contador++;
            return true;
        }

        public T ExtraerFrente()
        {
            if (Vacia())
            {
                return default(T);
            }

            Nodo nodoSacar = frente;
            T retorno = nodoSacar.Dato;

            frente = frente.Sig;

            if (frente == null)
            {
                final = null;
            }
            else
            {
                frente.Ant = null;
            }

            nodoSacar.Sig = null;
            nodoSacar.Ant = null;
            contador--;
            return retorno;
        }

        public T ExtraerFinal()
        {
            if (Vacia())
            {
                return default(T);
            }

            Nodo nodoSacar = final;
            T retorno = nodoSacar.Dato;

            final = final.Ant;

            if (final == null)
            {
                frente = null;
            }
            else
            {
                final.Sig = null;
            }

            nodoSacar.Sig = null;
            nodoSacar.Ant = null;
            contador--;
            return retorno;
        }

        public T[] Recorrer()
        {
            T[] elementos = new T[contador];
            Nodo actual = frente;
            int i = 0;

            while (actual != null)
            {
                elementos[i] = actual.Dato;
                actual = actual.Sig;
                i++;
            }

            return elementos;
        }

        public T[] RecorrerInverso()
        {
            T[] elementos = new T[contador];
            Nodo actual = final;
            int i = 0;

            while (actual != null)
            {
                elementos[i] = actual.Dato;
                actual = actual.Ant;
                i++;
            }

            return elementos;
        }

        public T Frente()
        {
            if (Vacia())
            {
                return default(T);
            }

            return frente.Dato;
        }

        public T Final()
        {
            if (Vacia())
            {
                return default(T);
            }

            return final.Dato;
        }

        public void Limpiar()
        {
            while (!Vacia())
            {
                ExtraerFrente();
            }
        }
    }
}