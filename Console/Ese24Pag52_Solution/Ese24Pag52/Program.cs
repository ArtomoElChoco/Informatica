using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese24Pag52
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n;

                do
                {
                    Console.Write("Inserisci il primo valore: ");
                    n1 = Convert.ToInt32(Console.ReadLine());
                }
                while (n1 <= 0);

                do
                {
                    Console.Write("Inserisci il primo valore: ");
                    n2 = Convert.ToInt32(Console.ReadLine());
                }
                while (n2 < n1);


            do
            {
                n = n1;
                n = n % 2;
                if (n != 0)
                {
                    Console.WriteLine(n1);
                    n1 = n1 + 1;
                }
                else
                    n1 = n1 + 1;
            }
            while (n1 <= n2);

            Console.ReadKey();
        }
    }
}
