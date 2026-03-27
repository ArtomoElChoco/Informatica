using System;
using System.Threading;
using System.Threading.Tasks;

namespace EserciziGrafica
{
	internal class Program
	{
		static void DisegnaMenu()
		{
			Console.Clear();
			Console.WriteLine("*** ESEMPIO MENU ***");
			Console.WriteLine("A) QUADRATO PIENO DI *");
			Console.WriteLine("B) QUADRATO PIENO DI * - COLORI ALTERNATI PER RIGHE");
			Console.WriteLine("C) QUADRATO PIENO DI * - COLORI ALTERNATI PER COLONNE");
			Console.WriteLine("D) QUADRATO PIENO DI * - COLORI ALTERNATI");
			Console.WriteLine("E) SCACCHIERA A COLORI ALTERNATI");
			Console.WriteLine("F) CORNICE QUADRATA - BIANCA");
			Console.WriteLine("G) CORNICE QUADRATA - COLORI ALTERNATI");
			Console.WriteLine("H) CORNICE QUADRATA CON DIAGONALE - BIANCA");
			Console.WriteLine("I) X-FACTOR - BIANCO");
			Console.WriteLine("J) TRIANGOLO DI *");
			Console.WriteLine("L) TRIANGOLO DI * BASSO");
			Console.WriteLine("M) TRIANGOLO DI * SPECCHIATO");
			Console.WriteLine("N) TRIANGOLO DI * BASSO SPECCHIATO");
			Console.WriteLine("O) CORNICE COLORATA MONITOR");
			Console.WriteLine("P) CORNICE MONITOR COLORI CASUALI");
			Console.WriteLine("R) CORNICE MONITOR COLORI CASUALI RALLENTATI");
			Console.WriteLine("S) CORNICE MONITOR COLORI CASUALI LENTI PROGRESSIVI");
			Console.WriteLine("\nQ) ESCI");
			Console.WriteLine("\nInserisci la SCELTA");
		}

		static void Main(string[] args)
		{
            int wWidth;
            int hHeight;
            int n;
			char scelta;
			do
			{
				DisegnaMenu();
				scelta = Console.ReadKey(true).KeyChar;
				switch (scelta)
				{
					case 'a':
					case 'A':
						Console.Clear();
						Console.WriteLine("ESERCIZIO A: Quadrato pieno di *");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						QuadratoPieno(n);
						Console.ReadKey(true);
						break;
					case 'b':
					case 'B':
						Console.Clear();
						Console.WriteLine("ESERCIZIO B: Quadrato pieno di * con colori alternati per RIGHE");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						QuadratoPienoColoriRighe(n);
						Console.ReadKey(true);
						break;
					case 'c':
					case 'C':
						Console.Clear();
						Console.WriteLine("ESERCIZIO C: Quadrato pieno di * con colori alternati per COLONNE");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						QuadratoPienoColoriColonne(n);
						Console.ReadKey(true);
						break;
					case 'd':
					case 'D':
						Console.Clear();
						Console.WriteLine("ESERCIZIO D: Quadrato pieno di * con colori alternati");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						QuadratoPienoColori(n);
						Console.ReadKey(true);
						break;
					case 'e':
					case 'E':
						Console.Clear();
						Console.WriteLine("ESERCIZIO E: Scacchiera di * con colori alternati");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						ScacchieraColori(n);
						Console.ReadKey(true);
						break;
					case 'f':
					case 'F':
						Console.Clear();
						Console.WriteLine("ESERCIZIO F: Cornice di * bianca");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						CorniceBianca(n);
						Console.ReadKey(true);
						break;
					case 'g':
					case 'G':
						Console.Clear();
						Console.WriteLine("ESERCIZIO G: Cornice di * con colori alternati");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						CorniceColoriAlternati(n);
						Console.ReadKey(true);
						break;
					case 'h':
					case 'H':
						Console.Clear();
						Console.WriteLine("ESERCIZIO H: Cornice di * bianca con diagonale");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						CorniceBiancaDiagonale(n);
						Console.ReadKey(true);
						break;
					case 'i':
					case 'I':
						Console.Clear();
						Console.WriteLine("ESERCIZIO I: X-FACTOR bianco");
						n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
						Console.WriteLine();
						XFactorBianco(n);
						Console.ReadKey(true);
						break;
					case 'j':
					case 'J':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO J: TRIANGOLO DI *");
                        n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
                        Console.WriteLine();
                        Triangolo(n);
                        Console.ReadKey(true);
						break;
					case 'l':
					case 'L':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO L: TRIANGOLO DI * BASSO");
                        n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
                        Console.WriteLine();
                        TriangoloCapovolto(n);
                        Console.ReadKey(true);
                        break;
					case 'm':
					case 'M':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO M: TRIANGOLO DI * SPECCHIATO");
                        n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
                        Console.WriteLine();
                        TriangoloSpecchiato(n);
                        Console.ReadKey(true);
                        break;
					case 'n':
					case 'N':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO N: TRIANGOLO DI * BASSO SPECCHIATO");
                        n = InserisciIntero("Inserisci numero di righe e colonne: ", 2, 10);
                        Console.WriteLine();
                        TriangoloSpecchiatoBasso(n);
                        Console.ReadKey(true);
                        break;
					case 'o':
					case 'O':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO O: CORNICE MONITOR COLORATA");
                        n = InserisciIntero("Inserisci dimensioni monitor: ", 10, Console.LargestWindowHeight);
                        Console.WriteLine();
                        hHeight = Console.WindowHeight;
                        wWidth = Console.WindowWidth;
                        CorniceColorataMonitor(n);
                        Console.ReadKey(true);
                        Console.SetWindowSize(wWidth, hHeight);
                        break;
					case 'p':
					case 'P':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO P: CORNICE MONITOR CON COLORI ALTERNATI");
                        n = InserisciIntero("Inserisci dimensioni monitor: ", 10, Console.LargestWindowHeight);
                        Console.WriteLine();
                        hHeight = Console.WindowHeight;
                        wWidth = Console.WindowWidth;
                        CorniceMonitorColoriCasuali(n);
                        Console.ReadKey(true);
                        Console.SetWindowSize(wWidth, hHeight);
						Console.CursorVisible = true;
                        break;
					case 'r':
					case 'R':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO R: CORNICE MONITOR CON COLORI ALTERNATI RALLENTATI");
                        n = InserisciIntero("Inserisci dimensioni monitor: ", 10, Console.LargestWindowHeight);
                        Console.WriteLine();
                        hHeight = Console.WindowHeight;
                        wWidth = Console.WindowWidth;
                        CorniceMonitorColoriCasuali(n, true);
                        Console.ReadKey(true);
                        Console.SetWindowSize(wWidth, hHeight);
                        Console.CursorVisible = true;
                        break;
					case 's':
					case 'S':
                        Console.Clear();
                        Console.WriteLine("ESERCIZIO S: CORNICE MONITOR CON COLORI ALTERNATI RALLENTATI PROGGRESSIVA");
                        n = InserisciIntero("Inserisci dimensioni monitor: ", 10, Console.LargestWindowHeight);
                        Console.WriteLine();
                        hHeight = Console.WindowHeight;
                        wWidth = Console.WindowWidth;
                        CorniceMonitorColoriCasuali(n, true, true);
                        Console.ReadKey(true);
                        Console.SetWindowSize(wWidth, hHeight);
                        Console.CursorVisible = true;
                        break;
                    case 'q':
					case 'Q':
						break;
					default:
						Console.WriteLine("Scelta non ammessa!");
						Console.ReadKey(true);
						break;
				}
			} while (scelta != 'q' && scelta != 'Q');
		}
        private static void CorniceMonitorColoriCasuali(int n, bool isDelay = false, bool isProgressive = false)
        {
            const int RITARDO = 50;
            ConsoleColor[] colori =
			{
			 	ConsoleColor.Red,ConsoleColor.DarkGreen,ConsoleColor.DarkCyan,ConsoleColor.DarkMagenta,ConsoleColor.DarkYellow,
			 	ConsoleColor.Magenta
			};
			Random rnd = new Random();
            Console.SetWindowSize(n, n); //Finestra quadrata n*n
            Console.Clear();
			Console.CursorVisible = false;
            //Console.ForegroundColor = ConsoleColor.Green;
            for (int j = 0; j < n; j++)
            {
				if(isDelay)
					Thread.Sleep(RITARDO);
				if (isProgressive) //cancello il character precedente
				{
					if (j > 0) Console.SetCursorPosition(j - 1, 0);
					Console.WriteLine(" ");
				}
				Console.ForegroundColor = colori[rnd.Next(colori.Length)];
                Console.SetCursorPosition(j, 0);
                Console.Write("*");
            }
            for (int i = 0; i < n; i++)
            {
                if (isDelay)
                    Thread.Sleep(RITARDO);
                if (isProgressive) //cancello il character precedente
                {
                    if (i < n) Console.SetCursorPosition(n - 1, i);
                    Console.WriteLine(" ");
                }
                Console.ForegroundColor = colori[rnd.Next(colori.Length)];
                Console.Write("*");
                Console.SetCursorPosition(n - 1, i);
            }
            for (int j = n - 2; j >= 0; j--)
            {
				if (isProgressive)
				{

				}
                Console.ForegroundColor = colori[rnd.Next(colori.Length)];
                Console.SetCursorPosition(j, n - 1);
                if (isDelay)
                    Thread.Sleep(RITARDO);
                Console.Write("*");
            }
            for (int i = n - 2; i > 0; i--)
            {
                Console.ForegroundColor = colori[rnd.Next(colori.Length)];
                Console.SetCursorPosition(0, i);
                if (isDelay)
                    Thread.Sleep(RITARDO);
                Console.Write("*");
            }
            Console.ResetColor();
        }

        private static void CorniceColorataMonitor(int n)
        {
			Console.SetWindowSize(n,n); //Finestra quadrata n*n
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.Green;
			for(int j = 0; j < n; j++)
			{
				Console.SetCursorPosition(j,0);
				Console.Write("*");
			}
			for(int i = 0; i < n; i++)
			{
				Console.SetCursorPosition(n - 1, i);
				Console.Write("*");
			}
            for (int j = n-2; j >= 0; j--)
            {
                Console.SetCursorPosition(j, n-1);
                Console.Write("*");
            }
			for(int i = n-2; i > 0; i--)
			{
				Console.SetCursorPosition(0, i);
				Console.Write("*");
			}
			Console.ResetColor();
        }

        private static void TriangoloSpecchiatoBasso(int n)
        {
            for (int i = n; i > 0; i--)
            {
                Console.Write("".PadLeft(n-i));
                for (int k = 0; k < i; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        private static void TriangoloSpecchiato(int n)
        {
			/*
            for (int i = 0; i < n; i++)
            {
				Console.Write("".PadLeft(n - i));
                for (int k = 0; k <= i; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
			*/
			for(int i = 0; i <= n; i++)
			{
				for(int j = n; j >= 0; j--)
				{
					if (j < i)
						Console.Write("* ");
					else
						Console.Write("  ");
				}
				Console.WriteLine();
			}
        }

        private static void TriangoloCapovolto(int n)
        {
            for (int i = n; i >= 0; i--)
            {
                for (int k = i; k > 0; k--)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        private static void Triangolo(int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int k = 0; k <= i; k++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        private static void XFactorBianco(int n)
		{
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					if (i == j || j == n - i - 1)
						Console.Write("* ");
					else
						Console.Write("  ");
				}
				Console.WriteLine();
			}
		}

		private static void CorniceBiancaDiagonale(int n)
		{
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					if (i == 0 || i == n - 1 || j == 0 || j == n - 1 || i == j)
						Console.Write("* ");
					else
						Console.Write("  ");
				}
				Console.WriteLine();
			}
		}

		private static void CorniceColoriAlternati(int n)
		{
			int conta;
			for (int i = 0; i < n; i++)
			{
				conta = i;
				for (int j = 0; j < n; j++)
				{
					if (i == 0 || i == n - 1 || j == 0 || j == n - 1)
					{
						//if (conta % 2 == 0)
						//	Console.ForegroundColor = ConsoleColor.Yellow;
						//else
						//	Console.ForegroundColor = ConsoleColor.Red;
						//EQUIVALENTE A:
						Console.ForegroundColor = (conta % 2 == 0) ? ConsoleColor.Yellow : ConsoleColor.Red;
						Console.Write("* ");
					}
					else
						Console.Write("  ");
					conta++;
				}
				Console.WriteLine();
			}
			Console.ResetColor();
		}

		private static void CorniceBianca(int n)
		{
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					if (i == 0 || i == n - 1 || j == 0 || j == n - 1)
						Console.Write("* ");
					else
						Console.Write("  ");
				}
				Console.WriteLine();
			}
		}

		private static void ScacchieraColori(int n)
		{
			int conta;
			for (int i = 0; i < n; i++)
			{
				conta = i;
				for (int j = 0; j < n; j++)
				{
					if (conta % 2 == 0)
						Console.ForegroundColor = ConsoleColor.Yellow;
					else
						Console.ForegroundColor = ConsoleColor.Red;
					Console.Write("* ");
					conta++;
				}
				Console.WriteLine();
			}
			Console.ResetColor();
		}

		private static void QuadratoPienoColori(int n)
		{
			int conta = 0;
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					if (conta % 2 == 0)
						Console.ForegroundColor = ConsoleColor.Yellow;
					else
						Console.ForegroundColor = ConsoleColor.Red;
					Console.Write("* ");
					conta++;
				}
				Console.WriteLine();
			}
			Console.ResetColor();
		}

		private static void QuadratoPienoColoriColonne(int n)
		{
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					if (j % 2 == 0)
						Console.ForegroundColor = ConsoleColor.Yellow;
					else
						Console.ForegroundColor = ConsoleColor.Red;
					Console.Write("* ");
				}
				Console.WriteLine();
			}
			Console.ResetColor();
		}

		private static void QuadratoPienoColoriRighe(int n)
		{
			for (int i = 0; i < n; i++)
			{
				if (i % 2 == 0)
					Console.ForegroundColor = ConsoleColor.Yellow;
				else
					Console.ForegroundColor = ConsoleColor.Red;
				for (int j = 0; j < n; j++)
				{
					Console.Write("* ");
				}
				Console.WriteLine();
			}
			Console.ResetColor();
		}

		private static void QuadratoPieno(int n)
		{
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					Console.Write("* ");
				}
				Console.WriteLine();
			}
		}

		/// <summary>
		/// Permette l'input controllato di numeri interi.
		/// </summary>
		/// <param name="messaggio">Il messaggio per l'utente.</param>
		/// <param name="min">Il valore minimo ammesso.</param>
		/// <param name="max">Il valore massimo ammesso.</param>
		/// <returns>Un numero intero che risponde ai requisiti richiesti.</returns>
		static int InserisciIntero(string messaggio = "Introduci un numero intero > 0: ", int min = 1, int max = 100) // parametri formale
		{
			//permette di inserire interi > 0
			int n;
			do
			{
				Console.Write("\n" + messaggio);
			} while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
			return n;
		}

	}
}
