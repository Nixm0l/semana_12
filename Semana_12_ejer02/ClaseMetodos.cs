using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12_ejer02
{
    public class ClaseMetodos
    {
        public static void ReemplazaValor(int pos , int ele)
        {
            Program.valorNumero[pos - 1] = ele;
        }
    }
}
