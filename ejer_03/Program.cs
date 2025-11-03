using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer_03
{
    internal class Program
    {
        public static int[] valorNumero = { 1, 2, 3, 4, 5 };
         static void Main(string[]args)
        {
            int pos = 2, ele = 10;
            ClaseMetodos.InsertaValores(pos, ele);

            for(int i =0; i< valorNumero.Length;i++)
            {
                Console.WriteLine(valorNumero[i]);
            }

        }
      
    }
}
