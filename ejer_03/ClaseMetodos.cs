using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer_03
{
    public class ClaseMetodos
    {
        public static void InsertaValores(int pos,int ele)
        {
            int valorPosicion;
            Array.Resize(ref Program.valorNumero, (Program.valorNumero.Length + 1));
            for (int i = (Program.valorNumero.Length - 1); i >= 0; i--)
                if(i== (pos-1))
                {
                    Program.valorNumero[i] = ele;
                    break;
                }
                else
                {
                    valorPosicion = Program.valorNumero[i + 1];
                    Program.valorNumero[1] = valorPosicion;
                }
        }
    }
}
