using System;
using System.Linq;
using System.Reflection;

namespace Impiccato
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            const int MAX_TENTATIVI = 6;
            string[] parole = {
                "cane", "gatto", "libro", "tavolo", "giorno",
                "scuola", "strada", "sole", "mare", "casa",
                "festa", "musica", "verde", "rosso", "blu",
                "pioggia", "vento", "nuvola", "ombrello", "bicchiere",
                "felice", "felicità", "viaggio", "riso", "spiaggia",
                "montagna", "parco", "amico", "felino", "animale",
                "notte", "stella", "magia", "sogno", "profumo",
                "fiori", "parola", "ponte", "città", "luna",
                "rosa", "mente", "dolce", "melodia",
                "sorriso", "amore", "chitarra", "pietra", "ventura"
                };

            bool vinto = false;

            do
            {
                string parolaSegreta = parole[rnd.Next(0, parole.Length)];
                char[] lettereIndovinate = new char[parolaSegreta.Length];
                int tentativiSbagliati = 0, tentativiresidui;
                do
                {
                    Console.Clear();

                    tentativiresidui = MAX_TENTATIVI - tentativiSbagliati;
                    DisegnaSituazione(lettereIndovinate, tentativiresidui);
                    DisegnaForca(tentativiSbagliati);

                    Console.Write("Inserisci una lettera: ");
                    char lettera = Console.ReadKey().KeyChar;

                    if (parolaSegreta.Contains(lettera.ToString()))
                    {
                        // Il carattere è presente
                        for(int i = 0; i < parolaSegreta.Length; i++)
                        {
                            if (parolaSegreta[i] == lettera)
                                lettereIndovinate[i] = lettera;
                        }
                    }
                    else
                    {
                        // Il carattere non è presente
                        tentativiSbagliati++;
                    }
                    vinto = true;
                    for(int i = 0; i < lettereIndovinate.Length; i++)
                    {
                        if (lettereIndovinate[i] == '\0')
                        {
                            vinto = false; 
                            break;
                        }
                    }

                } while (!vinto && tentativiSbagliati < MAX_TENTATIVI );
                if (vinto) {
                    Console.Clear();
                    DisegnaSituazione(lettereIndovinate, tentativiresidui);
                    DisegnaForca(MAX_TENTATIVI);
                    Console.WriteLine("\nBravo hai vinto");
                }
                else
                {
                    Console.Clear();
                    DisegnaSituazione(lettereIndovinate, tentativiresidui);
                    DisegnaForca(MAX_TENTATIVI);
                    Console.WriteLine($"\nHai perso. La parola segreta era {parolaSegreta}");
                }
                    Console.WriteLine("\n\nVuoi ancora giocare (Y/N)?");
            } while (Console.ReadKey(true).KeyChar.ToString().ToUpper() == "Y");
            Console.WriteLine("GAME OVER!");
            Console.ReadKey();
        }

        private static bool DisegnaSituazione(char[] lettereIndovinate, int tentativiresidui)
        {
            int Letteradaindovinare = 0;
            for(int i = 0; i <  lettereIndovinate.Length; i++)
            {
                if (lettereIndovinate[i] == '\0')
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("-");
                    Letteradaindovinare++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(lettereIndovinate[i]);
                }
                Console.ResetColor();
            }
            Console.WriteLine($"\n\nTentativi rimasti: {tentativiresidui}\n");
            return Letteradaindovinare == 0;
        }

        private static void DisegnaForca(int conta)
        {
            Console.WriteLine("  ----");
            Console.WriteLine(" |    |");
            switch (conta)
            {
                case 0: 
                    Console.WriteLine(" |");
                    Console.WriteLine(" |");
                    Console.WriteLine(" |");
                    break;
                case 1:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |");
                    Console.WriteLine(" |");
                    break;
                case 2:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |    |");
                    Console.WriteLine(" |");
                    break;
                case 3:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|");
                    Console.WriteLine(" |");
                    break;
                case 4:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|\\");
                    Console.WriteLine(" |");
                    break;
                case 5:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|\\");
                    Console.WriteLine(" |   /");
                    break;
                case 6:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|\\");
                    Console.WriteLine(" |   / \\");
                    break;
            }
            Console.WriteLine(" |");
            Console.WriteLine("_|____");
        }
    }
}
