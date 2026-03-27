using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForzaQuattro
{
    public class ClsUtils
    {
        public static int IntroduciNumero(string msg = "Introduci un intero: ", int min = 1, int max = 20)
        {
            Console.Write(msg);
            int num;
            while (!int.TryParse(Console.ReadLine(), out num) || num < min || num > max)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nIntrodurre un numero compreso tra " + min + " e " + max);
                Console.ResetColor();
                Console.Write("\n" + msg);
            }
            return num;
        }

        public static void AttesaTasto()
        {
            Console.WriteLine("\nPremi un tasto per continuare");
            Console.ReadKey(true);
        }
    }
}
