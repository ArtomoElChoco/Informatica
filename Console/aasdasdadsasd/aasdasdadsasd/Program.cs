using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aasdasdadsasd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            Console.WriteLine("Inserisci numero: ");
            string st = Console.ReadLine();
            
            bool success = int.TryParse(st, out a);
            if (success)
            {
                Console.WriteLine("Good boy");
            }
            else
                Console.WriteLine("Coglione");

        }
    }
}
