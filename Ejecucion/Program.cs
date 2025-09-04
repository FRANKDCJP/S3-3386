using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaDoble ld= new ListaDoble();
            ListaCircular lc = new ListaCircular();
            Cancion nuevacancion1 = new Cancion(1,"carnavales mix.mp3","carnavales");
            Cancion nuevacancion2 = new Cancion(2, "faraon love shady.mp3", "trap");
            Cancion nuevacancion3 = new Cancion(3, "la pituca.mp3", "chicha");
            lc.Insertar(nuevacancion1);
            lc.Insertar(nuevacancion2);   
            lc.Insertar(nuevacancion3);
          

            Console.WriteLine("Mostrar de primero a ultimo");
            lc.Mostrar_PU();

        
        //    Console.WriteLine("Mostrar de ultimo a primero");
        //    ld.Mostrar_UP();

        //    int buscar;

        //    Console.Write("Ingrese valor a eliminar: ");
        //    buscar= int.Parse(Console.ReadLine());

        //    ld.Eliminar(buscar);


        //    Console.WriteLine("Mostrar de primero a ultimo");
        //    ld.Mostrar_PU();
        //    Console.WriteLine("Mostrar de ultimo a primero");
        //    ld.Mostrar_UP();
        }
    }
}
