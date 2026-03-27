using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Menu
{
    internal class Program
        //I PARAMETRI FORMALI COMPAIONO NELL'INTESTAZIONE DI UN SOTTOPROGRAMMA!
        //I PARAMETRI ATTUALI COMPAIONO NEL RICHIAMO DEL SOTTOPROGRAMMA ATTUALE
        //CORRISPONDENZA TRA PF E PA: 
        //N = NUMERO stesso numero
        //O = ORDINE stesso ordine
        //T = TIPO stesso tipo di variabile
    {
        static Random rnd = new Random(); //variabile globale
        static void ScriviMenu()
        {
            Console.Clear();
            Console.WriteLine("*** MENU CONSOLE ***");
            Console.WriteLine("1. Media n valori");
            Console.WriteLine("2. Max n valori");
            Console.WriteLine("3. Fattoriale di n");
            Console.WriteLine("4. Piramide Fattoriale");
            Console.WriteLine("5. Fattori di n");
            Console.WriteLine("6. Numero Perfetto");
            Console.WriteLine("7. Numero Perfetto tra 1 e 10000");
            Console.WriteLine("8. Numero Primo");
            Console.WriteLine("9. Numeri Primi tra 1 e 1000");
            Console.WriteLine("A. Numeri Deficienti");
            Console.WriteLine("B. Successione di Fibonacci");
            Console.WriteLine("C. Contare il numero di tris");
            Console.WriteLine("D. N-simo Termine di Fibonacci");
            Console.WriteLine("E. Inserisci sino a negativi > positivi");
            Console.WriteLine("F. Numeri Triangolari");
            Console.WriteLine("G. Indovina il numero");
            Console.WriteLine("H. Indovina il numero con aiuto");
            Console.WriteLine("I. Moltiplicazione con somme successive");
            Console.WriteLine("J. Gioco del lancio dei dadi");
            Console.WriteLine("K. Divisione con sottrazione successive");
            Console.WriteLine("L. Somma dei dadi");
            Console.WriteLine("M. Disegno");
            Console.WriteLine("N. Verifica uguaglianza tra 2 medie");
            Console.WriteLine("Q. USCITA");
        }
        static void Main(string[] args)
        {
            char scelta; //variabile locale, solo utilizzabile qua dentro
            bool sceltaValida;
            int a, b;
            int n; //Variabile locale
            do
            {
                ScriviMenu();
                do
                {
                    sceltaValida = true;
                    Console.Write("\nInserisci la scelta: ");
                    scelta = Console.ReadKey().KeyChar;
                    switch (scelta)
                    {
                        case '1':
                            //double media = MediaNumeri(); //Richiamo a un sotto programma
                            n = InserisciIntero("Quanti numeri casuali vuoi generare? ", 1, 10);
                            Console.WriteLine($"\nLa media è {MediaNumeri(n).ToString()}");
                            AttesaTasto();
                            break;
                        case '2':
                            n = InserisciIntero();
                            Console.WriteLine($"\nIl massimo è {MaxNumeri(n).ToString()}");
                            AttesaTasto();
                            break;
                        case '3':
                            //Fattoriale(); Procedura
                            string f = Fattoriale_funzione();
                            Console.WriteLine(f);
                            AttesaTasto();
                            break;
                        case '4':
                            PiramideFattoriale();
                            AttesaTasto();
                            break;
                        case '5':
                            Fattore();
                            AttesaTasto();
                            break;
                        case '6':
                            NumerPerfetto();
                            AttesaTasto();
                            break;
                        case '7':
                            NumeroPerfettoCompreso();
                            AttesaTasto();
                            break;
                        case '8':
                            NumeroPrimo();
                            AttesaTasto();
                            break;
                        case '9':
                            NumeriPrimiTra();
                            AttesaTasto();
                            break;
                        case 'a':
                        case 'A':
                            NumeriDeficienti();
                            AttesaTasto();
                            break;
                        case 'b':
                        case 'B':
                            Fibonacci();
                            AttesaTasto();
                            break;
                        case 'c':
                        case 'C':
                            Console.WriteLine($"I tris sono {ContaTris().ToString()}");
                            AttesaTasto();
                            break;
                        case 'd':
                        case 'D':
                            a = NsimoFibonacci();
                            Console.WriteLine($"Il termine cercato è {a}");
                            AttesaTasto();
                            break;
                        case 'e':
                        case 'E':
                            NegativiPositivi();
                            AttesaTasto();
                            break;
                        case 'f':
                        case 'F':
                            NumeriTriangolari();
                            AttesaTasto();
                            break;
                        case 'g':
                        case 'G':
                            IndovinaNumero();
                            AttesaTasto();
                            break;
                        case 'h':
                        case 'H':
                            IndovinaAiuto();
                            AttesaTasto();
                            break;
                        case 'i':
                        case 'I':
                            Moltiplica();
                            AttesaTasto();
                            break;
                        case 'j':
                        case 'J':
                            n = InserisciIntero("Inserisci il numero di lanci dei 2 dadi: ", 1, 10); //Parametri attuali. Attualmente voglio che il programma agisca
                            string risultato = gioca(n); //richiama una funzione che restituisce una stringa e a cui passo il numero di giocate
                            Console.WriteLine("RISULTATO: " + risultato);
                            AttesaTasto();
                            break;
                        case 'k':
                        case 'K':
                            a = Genera_casuale(1, 100);
                            b = Genera_casuale(1, 100);
                            dividi(a, b); //Parametri attuali
                            AttesaTasto();
                            break;
                        case 'l':
                        case 'L':
                            n = InserisciIntero("Inserisci un numero tra 2 e 12", 2, 12);
                            Console.WriteLine($"Hai fatto {contaLanci(n).ToString()} lanci");
                            AttesaTasto();
                            break;
                        case 'm':
                        case 'M':
                            Disegno();
                            AttesaTasto(); 
                            break;
                        case 'n':
                        case 'N': //verificare uguaglianza tra 2 medie
                            n = InserisciIntero("Inserisci n tra 2 e 12: ", 2, 12);
                            int m = InserisciIntero("Inserisci m tra 2 e 12: ", 2, 12);
                            if (MediaNumeri(n) == MediaNumeri(m))
                                Console.WriteLine("\nMedie =");
                            else
                                Console.WriteLine("\nMedie !=");
                            AttesaTasto();
                            break;
                        case 'o':
                        case 'O': //prodotto di 2 numeri
                            //1° modo
                            //prodotto_1();
                            //2° modo
                            //Console.WriteLine("Il prodotto è "+prodotto_2().ToString());
                            //3° modo
                            a = InserisciIntero("Inserisci il moltiplicando: ", 1, 5);
                            b = InserisciIntero("Inserisci il moltiplicatore: ", 1, 5);
                            //Console.WriteLine("Il prodotto è " + prodotto_3(a, b).ToString());
                            //4° modo
                            prodotto_4(a, b);
                            AttesaTasto();
                            break;
                        case 'q':
                        case 'Q':
                            break;
                            default:
                               // entra qui se non entra in nessuno dei case precedenti
                               sceltaValida = false;
                               break;
                                }
                } while (!sceltaValida);
            } while (scelta.ToString().ToLower() != "q");
        }

        private static void prodotto_4(int a, int b)
        {
            Console.WriteLine($"Il prodotto è {a*b}");
        }

        private static int prodotto_3(int a, int b)
        {
            return a * b;
        }

        private static int prodotto_2() //funzione senza parametri formali
        {
            int a, b;
            a = InserisciIntero("Inserisci il moltiplicando (tra 1 e 5): ", 1, 5);
            b = InserisciIntero("Inserisci il moltiplicatore (tra 1 e 5): ", 1, 5);
            return a*b;
        }

        private static void prodotto_1()
        {
            int a, b;
            a = InserisciIntero("Inserisci il moltiplicando (tra 1 e 5): ", 1, 5);
            b = InserisciIntero("Inserisci il moltiplicatore (tra 1 e 5): ", 1, 5);
            Console.WriteLine($"Il prodotto è {a * b}");
        }

        private static string Fattoriale_funzione()
        {
            int n;
            int f = 1;
            string s = "";

            Console.WriteLine("\n* FATTORIALE DI UN NUMERO *");
            n = InserisciIntero("Inserisci un numero (n >= 0): ", 0);
            s = n.ToString()+"! = ";
            //Console.Write($"{n}! = ");
            for (int i = 1; i <= n; i++)
            {
                f = f * i;
                if (i == n)
                {
                    s = s + i.ToString() + " = ";
                    //Console.Write($"{i}");
                }
                else
                {
                    s = s + i.ToString()+"*";
                    //Console.Write($"{i}*");
                }
            }
            //Console.Write($" = {f}");
            s = s + f.ToString();  
            return s;
        }

        private static void Disegno()
        {
            int n;
            string c = "";
            n = InserisciIntero("Inserisci la lunghezza della figura: ", 1, 10);
            for (int i = 0; i < n; i++)
            {
                Console.Write("+");
            }
            Console.WriteLine("");
            for (int k = 1; k <= n - 2; k++)
            {
                Console.Write("+");
                for (int i = 1; i <= n - 2; i++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine("+");
            }
            for (int i = 0; i < n; i++)
                Console.Write("+");
            Console.WriteLine();
            Console.WriteLine();
            for(int i = 0; i < n; i++)
            {
                for(int k = 0; k <= i; k++)
                {
                    Console.Write("+");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            for (int i = n; i > 0; i--)
            {
                for (int k = i; k > 0; k--)
                {
                    Console.Write("+");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
             for (int i = 0; i < n; i++)
            {
                if (i % 2 != 0)
                {
                    Console.Write("#");
                    c = "#";
                }
                else
                {
                    Console.Write("+");
                    c = "+";
                }
            }
            Console.WriteLine("");
            for (int k = 1; k <= n - 2; k++)
            {
                if (c == "+")
                    Console.Write("+");
                if (c == "#")
                    Console.Write("#");
                    for (int i = 1; i <= n - 2; i++)
                    {
                        Console.Write(" ");
                    }
                if (c == "+")
                {
                    Console.WriteLine("+");
                    c = "#";
                }
                else
                {
                    Console.WriteLine("#");
                    c = "+";
                }
            }
            for (int i = 0; i < n; i++)
            {
                if(i % 2 != 0)
                    Console.Write("#");
                else
                    Console.Write("+");
            }
        }

        private static int contaLanci(int n)
        {
            int lanci = 0;
            int d1, d2;
            do
            {
                d1 = Genera_casuale(1, 7);
                d2 = Genera_casuale(1, 7);
                lanci++;
                Console.WriteLine($"\ndado1: {d1} dado2: {d2}");
            }
            while (d1 + d2 != n);
            return lanci;
        }

        private static void dividi(int a, int b)
        {
            int q = 0;
            Console.Write($"\n{a}%{b} = ");
            while(a >= b)
            {
                a -= b;
                q++;
            }
            Console.WriteLine($"\n{q} con resto = {a}");
        }

        private static string gioca(int n) //Parametro Formale
        {
            int cont1 = 0;
            int cont2 = 0;
            int d1, d2;
            for(int i = 1; i<=n; i++)
            {
                d1 = rnd.Next(1, 7);
                d2 = rnd.Next(1, 7);
                Console.Write($"Giocatore 1: {d1}-{d2}");
                if (d1 == d2)
                    cont1++;
                d1 = rnd.Next(1, 7);
                d2 = rnd.Next(1, 7);
                Console.WriteLine($" Giocatore 2: {d1}-{d2}");
                if (d1 == d2)
                    cont2++;
            }
            if (cont1 > cont2)
                return "Giocatore 1";
            if (cont1 == cont2)
                return "Pareggio";
            else
                return "Giocatore 2";
        }

        private static void Moltiplica()
        {
            int a, b;
            a = Genera_casuale(0, 10);
            b = Genera_casuale(0, 10);
            if (a == 0 || b == 0)
                Console.WriteLine($"\n{a}*{b} = 0");
            else
            {
                Console.Write($"\n{a}*{b} = ");
                for (int i = 1; i <= b; i++)
                {
                    if (i == b)
                        Console.Write($"{a} ");
                    else
                        Console.Write($"{a} + ");
                }
                int tot = a * b;
                Console.Write($"= {tot}");
            }
        }

        private static int Genera_casuale(int min, int max)
        {
            return rnd.Next(min, max);
        }

        private static void IndovinaAiuto()
        {
            const int MAX_INPUT = 10;
            int n, c = 0;
            Console.WriteLine("\nIndovina il numero da 1 a 100 con aiuto!");
            int x = Genera_casuale(1, 101);
            do
            {
                n = InserisciIntero("Indovina: ");
                c++;
                if (n > x)
                {
                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine("Alto");
                    Console.ResetColor();
                }
                if (n < x)
                {
                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine("Basso");
                    Console.ResetColor();
                }
             }
            while (n != x && c != MAX_INPUT);
            if (c > MAX_INPUT)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Hai perso! Il numero era {x}! Paga 5 euro per poter rigiocare");
                Console.ResetColor();
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.Write($"\n Hai indovinato in {c} tentativi");
                Console.ResetColor();
            }
        }

        private static void IndovinaNumero()
        {
            const int MAX_T = 5;
            int n, c = 0, x;
            Console.WriteLine("\nIndovina il numero da 1 a 10!");
            do
            {
                x = Genera_casuale(1, 10);
                n = InserisciIntero("Indovina: ", 1, 10);
                c++;
                if (x == n)
                    Console.WriteLine("Hai Indovinato");
                else
                {
                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine($"Ritenta, il numero era {x}");
                    Console.ResetColor();
                }
            }
            while(n != x && c != MAX_T);
            if (c == MAX_T)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Hai perso! Paga 5 euro per poter rigiocare");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor= ConsoleColor.Green;
                Console.Write($"\n Hai indovinato in {c} tentativi");
                Console.ResetColor();
            }
        }

        private static void NumeriTriangolari()
        {
            int n, a = 1, b = 2, c = 3;

            n = InserisciIntero("Quante terne di numeri triangolari vuoi?: ");
            for(int i = 1; i <= n; i++)
            {
                Console.WriteLine($"{a} - {b} - {c}");
                a = c;
                b++;
                c = a + b;
            }
        }

        private static void CastelloFibonacci()
        {
            int a = 0, b = 1, c;
            Console.WriteLine();
            for (int n = 0; n < 10; n++)
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"{a} + {b} = ");
                    c = a + b;
                    a = b;
                    b = c;
                    Console.WriteLine($"{b}");
                }
            }
        }

        private static void NegativiPositivi()
        {
            int p = 0, n = 0, x;
            Console.WriteLine("\n* NEGATIVI > POSITIVI *");
            do
            {
                x = InserisciIntero("Inserisci un valore positivo o negativo: ", int.MinValue, int.MaxValue);
                if (x >= 0)
                    p++;
                else
                    n++;
            }
            while (n <= p);
            Console.Write($"Trovati {p} positivi e {n} negativi");

        }

        private static int NsimoFibonacci()
        {
            int n, a = 0, b = 1, c;
            Console.WriteLine("\n* SEQUENZA DI FIBONACCI *");

            n = InserisciIntero("Quale termine vuoi?: ", 1, 30);
            for (int i = 0; i < n-1; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }
            return a;
        }

        private static int ContaTris()
        {
            int n, c = 0;

            n = InserisciIntero("Inserisci il numero di volte da lanciare > 0: ");
            for(int i = 1; i <= n; i++)
            {
                int x1 = Genera_casuale(1, 6);
                int x2 = Genera_casuale(1, 6);
                int x3 = Genera_casuale(1, 6);
                Console.Write($"\n{x1}, {x2}, {x3}");
                if (x1 == x2 && x2 == x3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(" TRIS!");
                    Console.ResetColor();
                    c++;
                }
            }
            return c;
        }

        static void AttesaTasto()
        {
            Console.WriteLine("\n(premi un tasto per continuare)");
            Console.ReadKey();
        }

        /// <summary>
        /// Permette l'input controllato di numeri interi 
        /// </summary>
        /// <param name="messaggio">Il messaggio per l'utente</param>
        /// <param name="min">Il valore minimo ammesso</param>
        /// <param name="max">Il valore massimo ammesso</param>
        /// <returns>Un numero intero che risponde ai requisiti richiesti</returns>
        static int InserisciIntero(string messaggio = "Introduci un numero intero: ", int min = 1, int max = 100) //parametro formale, cambia il messaggio in base alla scelta del creator
        {
            int n;
            do
            {
                Console.Write("\n"+messaggio);
            } while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
            return n;
        }

        static double MediaNumeri(int n)
        {
            int somma; //variabili locali 
            double media;
            Console.WriteLine("\n* MEDIA DI N NUMERI CASUALI *");
            //n = InserisciIntero("Inserisci il numero di valori da generare > 0: ", 1, 10); //parametri attuali su cui lavoro adesso
            somma = 0;
            for (int i = 0; i < n; i++)
            {
                int x = Genera_casuale(1, 10); // genera tra 1 e 100
                Console.Write(x + " ");
                somma += x;
            }
            // Console.WriteLine($"\nLa somma è {somma}");
            media = (double)somma / n; // cast a double per fare divisione reale
            //Console.WriteLine($"\nLa media è {media:0.00}"); //Uso quello per abbreviare i numeri con la virgola, va bene anche: valore.ToString("0.00")
            //Console.WriteLine($"\nLa media è {media.ToString("0.00")}");
            //Console.WriteLine($"\nLa media è {media.ToString("f2")}");
            return media;
        }

        static int MaxNumeri(int n)
        {
            int max;
            Console.WriteLine("\n* MAX DI N NUMERI CASUALI *");
            max = int.MinValue; //Rappresenta il valore minimo che può avere Int!
            for (int i = 0; i < n; i++)
            {
                int x = Genera_casuale(1, 100); // genera tra 1 e 100
                Console.Write(x + " ");
                if (x > max) max = x;
            }
            //Console.WriteLine($"\nIl massimo è {max}");
            return max;
        }

        static void Fattoriale()
        {
            int n;
            int f = 1;

            Console.WriteLine("\n* FATTORIALE DI UN NUMERO *");
            n = InserisciIntero("Inserisci un numero (n >= 0): ", 0);

            Console.Write($"{n}! = ");
            for (int i = 1; i <= n; i++) {
                f = f * i;
                if(i == n)
                {
                    Console.Write($"{i}");
                }
                else
                Console.Write($"{i}*");
              }
            Console.Write($" = {f}");
        }
        
        static void PiramideFattoriale()
        {
            int f = 1;
            int np;

            Console.WriteLine("\n* FATTORIALE DI UN NUMERO *");
            np = 0;
            for (int k = 0; k <= 15; k++)
            {
                Console.WriteLine();
                f = 1;
                np = np + 1;
                Console.Write($"{k} =");
                for (int i = 1; i < np; i++)
                {
                    f = f * i;
                    if (i == np)
                    {
                        Console.Write($"{i}");
                    }
                    else
                        Console.Write($"{i}*");
                }
                Console.Write($" = {f}");
            }
        }
             
        static void Fattore()
        {    
            int n;
             
            Console.WriteLine("\n* FATTORI DI UN NUMERO *");
             
            n = InserisciIntero("Inserisci un numero (n > 0): ", 1, int.MaxValue);
             
            Console.Write($"I fattori di {n} sono: 1, ");
            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                    Console.Write($"{i}, ");
            }
            Console.Write($"{n}");

        }

        static void NumerPerfetto()
        {
            int n, s = 1;
            
            Console.WriteLine("\n* NUMERO PERFETTO *");
            n = InserisciIntero("Inserisci un numero (n > 0): ", 1, int.MaxValue);

            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    s += i; //+= fa la stessa funzione che dire s = s + i
                }
            }
            if (s == n)
                Console.Write($"{n} è un numero perfetto");
            else
                Console.Write($"{n} non è un numero perfetto");

        }
    
        static void NumeroPerfettoCompreso()
        {    
            int s = 0;
             
            Console.WriteLine("\n* NUMERO PERFETTO *");
              
            for (int n = 1; n <= 10000; n++)
            {
                s = 0;
                for (int i = 1; i < n; i++)
                {
                    if (n % i == 0)
                    {
                        s += i;
                    }
                }
                if (s == n)
                    Console.WriteLine($"{n} è un numero perfetto");
             
            }
        }
    
        static void NumeroPrimo()
        {
            Console.WriteLine("\n* NUMERO PRIMO *");
            
            int n, i;
            n = InserisciIntero("Inserisci un numero (n > 0): ");

            if (n % 2 == 1)
            {
                i = 3;
                while (n%i != 0 && i < n/2)
                    i += 2;
                if (n % i == 0)
                    Console.WriteLine("Non primo");
                else
                    Console.WriteLine("Primo");
            }
            else
                Console.WriteLine("Non primo");
        }

        static void NumeriPrimiTra()
        {
            int i;

            Console.WriteLine();
            Console.WriteLine("3");
            for (int n = 2; n <= 1000; n++)
            {
                if (n % 2 == 1)
                {
                    i = 3;
                    while (n % i != 0 && i < n / 2)
                        i += 2;
                    if(n%i!=0)
                        Console.WriteLine(n);
                }
            }
        }

        static void NumeriDeficienti()
        {
            int n, s = 1;

            Console.WriteLine("\n* NUMERO DEFICIENTE *");
            n = InserisciIntero("Inserisci un numero (n > 0): ");

            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    s += i; //+= fa la stessa funzione che dire s = s + i
                }
            }
            if (s < n)
                Console.Write($"{n} è un numero deficiente");
            else
                Console.Write($"{n} non è un numero deficiente");
        }

        static void Fibonacci()
        {
            //richiamo di funzione con passaggio PARAMETRI ATTUALI!
            int n, a = 0, b = 1, c;
            Console.WriteLine("\n* SEQUENZA DI FIBONACCI *");

            n = InserisciIntero("Inserisci quanti numeri vuoi visualizzare (n > 0): ", 1);
            for(int i = 0; i < n; i++)
            {
                if (i == n)
                {
                    Console.Write($"{a}");
                }
                else {
                    Console.Write($"{a}, ");
                }
                c = a + b;
                a = b;
                b = c;
            }


        }

    }
}
