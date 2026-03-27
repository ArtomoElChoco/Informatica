using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esercizi
{
    internal class Program
    {
        static Random rnd = new Random(); 
        static void Main(string[] args)
        {
            n29pag85();
            n28pag85();

            Console.ReadKey();
        }

        private static void n28pag85()
        {
            int[] a = { 1, 2, 3, 4, 5 };
            int x = rnd.Next(0, a.Length);
            for (int i = 0; i < a.Length; i++) { 
                
            }
        }

        private static void n29pag85()
        {
            int[] f = new int[10];
            for(int i = 0; i < 100; i++)
            {
                f[rnd.Next(0, 10)]++;
            }
            for (int i = 0; i < f.Length; i++)
            {
                Console.Write($"{i}:");
                for(int j = 0; j < f[i]; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

        }
        private static void stampavettor(int[] a, string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write($"{a[i]} ");
            }
            Console.WriteLine("");
        }
    }
}
