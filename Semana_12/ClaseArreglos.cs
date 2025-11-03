using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12
{
    public class ClaseArreglos
    {
     
       //Creamos un metodo para ingresar un valor al arreglo en el ultimo indice
       public static void InsertarValor(int ele)
        {

            //Para cambiar el tamaño de un arreglo
            Array.Resize(ref Program.valorNumero, Program.valorNumero.Length + 1);
            //Asignamos el valor ingresado en ele parametro a la ultima pposiciom del arreglo
            Program.valorNumero[Program.valorNumero.Length - 1] = ele;

        }
    }
}
