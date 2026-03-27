using Matrice;
using System;
using Utils;

namespace Matrici3B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char scelta;
            int[,] a, b;
            int r, c, dim;
            int[] v;
            do
            {
                scelta = DisegnaMenu();
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        a = ClsMatrici.GeneraMatRettangolare();
                        Console.WriteLine($"La somma degli elementi della matrice è: {ClsMatrici.SommaMat(a).ToString()}");
                        break;
                    case 'b':
                    case 'B':
                        a = ClsMatrici.GeneraMatRettangolare();
                        Console.WriteLine($"Il valore massimo della matrice è: {ClsMatrici.MaxMat(a).ToString()}");
                        break;
                    case 'c':
                    case 'C':
                        a = ClsMatrici.GeneraMatRettangolare();
                        Console.WriteLine($"La media dei valori della matrice è: {ClsMatrici.MedMat(a).ToString("F2")}");
                        break;
                    case 'd':
                    case 'D':
                        a = ClsMatrici.GeneraMatRettangolare();
                        Console.WriteLine($"La media dei valori della matrice è: {ClsMatrici.MedMatSec(a).ToString("F2")}");
                        break;
                    case 'e':
                    case 'E':
                        a = ClsMatrici.GeneraMatRettangolare();
                        Console.WriteLine($"La somma della cornice è: {ClsMatrici.SommaCorn(a).ToString()}");
                        break;
                    case 'f':
                    case 'F':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaMatColorata(a);
                        break;
                    case 'g':
                    case 'G':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaMatColorataSec(a);
                        break;
                    case 'h':
                    case 'H':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaMatDiagonale(a);
                        break;
                    case 'i':
                    case 'I':
                        a = ClsMatrici.GeneraMatRettangolare();
                        ClsMatrici.ColoraCorniceMat(a);
                        break;
                    case 'l':
                    case 'L':
                        a = ClsMatrici.GeneraMatRettangolare();
                        int x = ClsUtils.IntroduciNumero("Inserisci il numero da cercare (1...100): ", 1, 99);
                        Console.WriteLine($"Il valore {x} compare {ClsMatrici.ContaXinMat(a, x)} volte nella matrice");
                        ClsMatrici.StampaXColorata(a, x);
                        break;
                    case 'm':
                    case 'M':
                        a = ClsMatrici.GeneraMatQuadrata();
                        int riga = ClsUtils.IntroduciNumero("Introduci i: ", 0, a.GetLength(0)-1);
                        int colonna = ClsUtils.IntroduciNumero("Introduci j: ", 0, a.GetLength(0)-1);
                        if (ClsMatrici.VerificaSommaRigaUgualeSommaColonna(a, riga, colonna))
                        {
                            Console.WriteLine("Somme ==");
                        }
                        else
                            Console.WriteLine("Somme !=");
                        ClsMatrici.StampaRigaIeColonnaJ(a, riga, colonna);
                        break;
                    case 'n':
                    case 'N':
                        a = ClsMatrici.GeneraMatQuadrata();
                        if (ClsMatrici.MediaDp(a) == ClsMatrici.MediaDs(a))
                            Console.WriteLine("Medie ==");
                        else
                            Console.WriteLine("Medie !=");
                        ClsMatrici.StampaMatDiagonale(a);
                        break;
                    case 'o':
                    case 'O':
                        a = ClsMatrici.GeneraMatRettangolare();
                        if (ClsMatrici.ElementiTuttiUguali(a))
                            Console.WriteLine("Elementi tutti uguali");
                        else
                            Console.WriteLine("Elementi diversi");
                        break;
                    case 'p':
                    case 'P':
                        a = ClsMatrici.GeneraMatRettangolare();
                        if (ClsMatrici.MatriceOrdinata(a))
                            Console.WriteLine("Matrice ordinata");
                        else
                            Console.WriteLine("Matrice disordinata");
                        break;
                    case 'r':
                    case 'R':
                        a = ClsMatrici.GeneraMatRettangolare();
                        if (ClsMatrici.MatriceUnitaria(a))
                            Console.WriteLine("Matrice unitaria");
                        else
                            Console.WriteLine("Matrice NON unitaria");
                        break;
                    case 's':
                    case 'S':
                        a = new int[3, 3] { { 0, 1, 0 },  { 1, 1, 1 }, { 0, 1, 0 } };
                        if (ClsMatrici.MatriceCroce(a))
                            Console.WriteLine("Matrice con croce");
                        else
                            Console.WriteLine("Matrice NON con croce");
                        break;
                    case 't':
                    case 'T':
                        a = new int[3, 4] { { 0, 0, 0, 0 }, { 0, 0, 0, 1 }, { 0, 0, 0, 0 } };
                        ClsMatrici.StampaMat(a);
                        if (ClsMatrici.MatriceNulla(a))
                            Console.WriteLine("Matrice NULLA");
                        else
                            Console.WriteLine("Matrice NON NULLA");
                        break;
                    case 'u':
                    case 'U':
                        a = ClsMatrici.GeneraMatQuadrata();
                        b = ClsMatrici.GeneraMatQuadrata();
                        if (ClsMatrici.MediaDp(a) == ClsMatrici.MediaDp(b))
                            Console.WriteLine("media DP uguali");
                        else
                            Console.WriteLine("media DP diverse");
                            break;
                    case 'v':
                    case 'V':
                        a = ClsMatrici.GeneraMatRettangolare();
                        b = ClsMatrici.GeneraMatRettangolare();
                        if (ClsMatrici.MatriciUguali(a,b))
                            Console.WriteLine("matrici uguali");
                        else
                            Console.WriteLine("matrici diverse");
                        break;
                    case 'w':
                    case 'W':
                        a = ClsMatrici.GeneraMatRettangolare();
                        ClsMatrici.SommainVettoreRighe(a);
                        break;
                    case 'x':
                    case 'X':
                        a = ClsMatrici.GeneraMatRettangolare();
                        ClsMatrici.SommainVettoreColonne(a);
                        break;
                    case 'y':
                    case 'Y':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaTriangoloSopraDP(a);
                        break;
                    case 'z':
                    case 'Z':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaTriangoloSottoDP(a);
                        break;
                    case 'k':
                    case 'K':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaTriangoloSopraDPColorato(a);
                        break;
                    case 'j':
                    case 'J':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.StampaTriangoloSottoDPColorato(a);
                        break;
                    case '0':
                        a = ClsMatrici.GeneraMatRettangolare();
                        x = ClsUtils.IntroduciNumero("Introduci il numero da cercare: ", 1, 99);
                        ClsMatrici.TrovaXMatrice(a, x);
                        break;
                    case '1':
                        a = ClsMatrici.GeneraMatQuadrata();
                        x = ClsUtils.IntroduciNumero("Introduci il numero da cercare: ", 1, 99);
                        ClsMatrici.ContaXTriangoloSopraDP(a, x);
                        break;
                    case '2':
                        a = ClsMatrici.GeneraMatQuadrata();
                        x = ClsUtils.IntroduciNumero("Introduci il numero da cercare: ", 1, 99);
                        ClsMatrici.TrovaXTriangoloSopraDP(a, x);
                        break;
                    case '3':
                        a = ClsMatrici.GeneraMatQuadrata();
                        x = ClsUtils.IntroduciNumero("Introduci il numero da cercare: ", 1, 99);
                        ClsMatrici.TrovaXTriangoloSottoDP(a, x);
                        break;
                    case '4':
                        a = ClsMatrici.GeneraMatQuadrata();
                        x = ClsUtils.IntroduciNumero("Introduci il numero da cercare: ", 1, 99);
                        ClsMatrici.ContaXTriangoloSottoDP(a, x);
                        break;
                    case '5':
                        //a = ClsMatrici.GeneraMatQuadrata();
                        a = new int[3,3] { {0,0,0}, {0,0,0}, {0,0,0} };
                        ClsMatrici.StampaMat(a);
                        if (ClsMatrici.QuadratoMagico(a))
                            Console.WriteLine("Quadrato Magico");
                        else
                            Console.WriteLine("Quadrato NON Magico");
                            break;
                    case '6':
                        //a = ClsMatrici.GeneraMatQuadrata();
                        char[,] t = new char[3, 3] { {'-','-','-'}, { '-', '-', '-' }, { '-', '-', '-' } };
                        ClsMatrici.Tris(t);
                        break;
                    case '7':
                        r = ClsUtils.IntroduciNumero("Inserisci la lunghezza delle righe: ");
                        c = ClsUtils.IntroduciNumero("Inserisci la lunghezza delle colonne: ");
                        a = new int[r, c];
                        ClsMatrici.CaricamentoPosCasuale(a);
                        break;
                    case '8':
                        a = ClsMatrici.GeneraMatQuadrata();
                        ClsMatrici.TrovaRigaoColonnaSommaMaggiore(a);
                        break;
                    case '9':
                        //a = ClsMatrici.GeneraMatQuadrata();
                        a = new int[3, 3] { { 0, 1, 2 }, { 1, 0, 3 }, { 2, 3, 0 } };
                        ClsMatrici.StampaMat(a);
                        if (ClsMatrici.MatriceQuadrataSimmetrica(a))
                            Console.WriteLine("Matrice quadrata simmetrica");
                        else
                            Console.WriteLine("Matrice quadrata NON simmetrica");
                        break;
                    case '!':
                        a = ClsMatrici.GeneraMatQuadrata();
                        x = ClsUtils.IntroduciNumero("Inserisci numero da cercare: ", 1, 99);
                        ClsMatrici.TrovaNinMatrice(a,x);
                        break;
                    case '£':
                        //a = ClsMatrici.GeneraMatQuadrata();
                        a = new int[4, 4] { { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } };
                        ClsMatrici.VerificareMatPalindroma(a);
                        break;
                    case 'q':
                    case 'Q':
                        break;
                    default:
                        Console.WriteLine("\nScelta non ammessa: RIPROVA!");
                        Console.ReadKey(true);
                        break;
                }
                if (scelta != 'q' && scelta != 'Q')
                    ClsUtils.AttesaTasto();
            } while (scelta.ToString().ToLower() != "q");
        }
        private static char DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** MENU MATRICI ***");
            Console.WriteLine("A) Somma Elmenti Matrice");
            Console.WriteLine("B) Massimo della Matrice");
            Console.WriteLine("C) Media della Diagonale Principale");
            Console.WriteLine("D) Media della Diagonale Secondaria");
            Console.WriteLine("E) Somma Cornice");
            Console.WriteLine("F) Colora la Diagonale Principale");
            Console.WriteLine("G) Colora la Diagonale Secondaria");
            Console.WriteLine("H) Colora la Diagonale");
            Console.WriteLine("I) Colorare la Cornice");
            Console.WriteLine("L) Conta occorrenze X in matrice");
            Console.WriteLine("M) Verifica somma riga i e colonna j uguali");
            Console.WriteLine("N) Verifica media DP == media DS");
            Console.WriteLine("O) Verifica se tutti elementi sono uguali");
            Console.WriteLine("P) Verifica se una matrice è ordinata");
            Console.WriteLine("R) Verifica se una matrice quadrata è unitaria");
            Console.WriteLine("S) Verifica se una matrice quadrata ha una croce");
            Console.WriteLine("T) Verifica se una matrice è nulla");
            Console.WriteLine("U) Verifica se due matrici hanno media DP uguale");
            Console.WriteLine("V) Verifica se due matrici sono uguali");
            Console.WriteLine("W) Carica in vettore colonna somma righe matrice");
            Console.WriteLine("X) Carica in vettore riga somma colonne matrice");
            Console.WriteLine("Y) Stampa triangolo sopra DP matrice quadrata");
            Console.WriteLine("Z) Stampa triangolo sotto DP matrice quadrata");
            Console.WriteLine("K) Stampa triangolo sopra DP matrice quadrata colorato");
            Console.WriteLine("J) Stampa triangolo sotto DP matrice quadrata colorato");
            Console.WriteLine("0) Trova x nel triangolo sopra DP matrice quadrata senza ripetizioni e disordinata");
            Console.WriteLine("1) Conta occorrenze X in triangolo sopra DP matrice quadrata");
            Console.WriteLine("2) Trova x nel triangolo sopra DP matrice quadrata senza ripetizioni e disordinata");
            Console.WriteLine("3) Trova x nel triangolo sotto DP matrice quadrata senza ripetizioni e disordinata");
            Console.WriteLine("4) Conta occorrenze X in triangolo sotto DP matrice quadrata");
            Console.WriteLine("5) Quadrato Magico");
            Console.WriteLine("6) TRIS");
            Console.WriteLine("7) Caricamento Matrice Posizione Casuale");
            Console.WriteLine("8) Trova colonna o riga con la somma più alta");
            Console.WriteLine("9) Verifica matrice quadrata simmetrica");
            Console.WriteLine("!) Verificare N nella matrice 9x9");
            Console.WriteLine("£) Verificare se Somma Palindroma per riga");
            Console.WriteLine("\nQ) ESCI");
            Console.WriteLine("\nInserisci la SCELTA");
            return Console.ReadKey(true).KeyChar;
        }
    }
}