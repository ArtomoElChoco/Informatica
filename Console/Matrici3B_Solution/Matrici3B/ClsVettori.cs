using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matrici3B
{
    internal class ClsVettori
    {
        internal static void StampaVettore(int[] v)
        {
            Console.WriteLine();
            for (int i = 0; i < v.Length; i++) { 
                Console.WriteLine(v[i]);
            }
        }
    }
}
