using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaCircular
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        //insertar
        public void Insertar(Cancion dato)
        {  //dato = cancion2
            //1. Crear el nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = dato; // nuevo = cancion2
           
            //2. enlazar el nodo
            if (primero == null)//vacia
            {
                primero = nuevo;
                ultimo = nuevo;
                ultimo.sig = primero;//circular
            }
           
            //primero
                       //ultimo
            else 
            {
                ultimo.sig = nuevo;  
                ultimo = nuevo;
                ultimo.sig = primero;//circular
            }
            //este codigo lo convierte en una lista circular
            //ultimo.sig = primero;
            //primero.ant = ultimo;
        }
        //mostrar
        public void Mostrar_PU()
        {
            //cancion1->cancion2->[cancion1]
            Nodo temp = primero;
            do
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            } while (temp != primero);
        }


    }
}
