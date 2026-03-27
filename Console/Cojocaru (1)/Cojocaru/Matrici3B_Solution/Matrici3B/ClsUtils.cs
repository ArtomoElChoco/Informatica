using System;

namespace Utils
{
    public class ClsUtils
    {
        public static int IntroduciNumero(string messaggio = "Introduci un intero: ", 
            int min = 1, int max = 20)
        {
            Console.Write(messaggio);
            int num;
            while (!int.TryParse(Console.ReadLine(), out num) || num < min || num > max)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nIntrodurre un numero compreso tra " + min + " e " + max);
                Console.ResetColor();
                Console.Write("\n" + messaggio);
            }
            return num;
        }

        public static void AttesaTasto()
        {
            Console.WriteLine("\nPremi un tasto per continuare");
            Console.ReadKey(true); // il parametro true evita la visualizzazione del tasto
        }
    }
}
