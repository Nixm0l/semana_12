using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12_ejer02
{
    internal class Program
    {
        public static int[] valorNumero = { 1, 2, 3, 4, 5 };
        static void Main(string[] args)
        {
            int pos, nuevoValor;

            Console.Write("IOngrese el indice a modificar: ");
            pos = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrse el nuevo valor: ");
            nuevoValor = Convert.ToInt32(Console.ReadLine());

            ClaseMetodos.ReemplazaValor(pos, nuevoValor);
            for(int i=0; i<valorNumero.Length;i++)
            {
                Console.Write(valorNumero[i]);
            }
        }   
    }
}
