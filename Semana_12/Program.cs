using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12
{
    internal class Program
    {
        //declaramos un arreglo global
        public static int[] valorNumero= new int[0];
        static void Main(string[] args)
        {
            int numero;
            char seguir;

            do
            {
                Console.Write("Ingrese un numero:");
                numero = Convert.ToInt32(Console.ReadLine());


                ClaseArreglos.InsertarValor(numero);
                ListaArreglo();


                //Consultamos si desea seguir ingresando numeros
                Console.Write("\nDesea seguir [S/N]: ");
                seguir = Convert.ToChar(Console.ReadLine().ToUpper());

            } while (seguir == 'S');
            
        }

        //Metodo para listar el arreglo
        static void ListaArreglo()
        {
            for (int i = 0; i < valorNumero.Length; i++)
            {
                Console.Write("|" + valorNumero[i]);
            }
        }


    }
}
