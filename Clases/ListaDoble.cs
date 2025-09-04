using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaDoble
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        //insertar
        public void Insertar(Cancion dato)
        {
            //1. Crear el nodo
            Nodo nuevo= new Nodo();
            nuevo.dato = dato;

            //2. enlazar el nodo
            if (primero==null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.sig = nuevo;
                nuevo.ant = ultimo;
                ultimo = nuevo;
            }
            //este codigo lo convierte en una lista circular
            //ultimo.sig = primero;
            //primero.ant = ultimo;
        }
        //mostrar
        public void Mostrar_PU()
        {
            Nodo temp= primero;
            while (temp!=null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
        public void Mostrar_UP()
        {
            Nodo temp = ultimo;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.ant;
            }
        }
        //eliminar
        public void Eliminar(int codigoAborrar)
        {
            Nodo temp = primero;
            while (temp != null)
            {
                if (temp.dato.codigoCancion == codigoAborrar)
                {
                    //Proceso de eliminar
                    if (temp == primero)
                    {
                        primero = primero.sig;
                        primero.ant = null;
                    }
                    else if (temp == ultimo)
                    {
                        ultimo = ultimo.ant;
                        ultimo.sig = null;
                    }
                    else
                    {
                        temp.ant.sig = temp.sig;
                        temp.sig.ant = temp.ant;
                    }
                    return;
                }
                temp = temp.sig;
            }
            Console.WriteLine("No se encontro el dato");
        }
    }
}
