using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cancion
    {
        public int codigoCancion;
        public string NombreCancion;
        public string Genero;

        public Cancion(int codigoCancion, string nombreCancion, string genero)
        {
            this.codigoCancion = codigoCancion;
            NombreCancion = nombreCancion;
            Genero = genero;
        }

        public override string ToString()//formatear cada objeto de la clase 
            //para que cada dato de esta clase se vea como yo quiero!
        {
            return "Codigo: "+codigoCancion+ "Nombre: "+NombreCancion+"genero: "+Genero;
             
        }
    }
}
