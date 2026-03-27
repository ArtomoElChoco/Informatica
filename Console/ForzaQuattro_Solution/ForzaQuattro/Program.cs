using System;
using System.Windows.Forms;

namespace ForzaQuattro
{
    internal class Program
    {
        static void Inizializza()
        {
            const int N_RIGHE = 6;
            const int N_COLONNE = 7;
            char[,] campo; // Matrice campo gara e inserimento gettoni
            char giocatoreCorrente; // 'X' oppure '0' per i giocatori
            int colonna; // Colonna per l'inserimento del gettone (in input)
            int riga; // Salvo riga dove il gettone viene posizionato (calcolato)
            bool vittoria; // Diventa true se qualcuno vince
            bool campoPieno; // Diventa true se il campo è pieno e quindi il gioco finisce in pareggio


            do
            {
                //Inizializzo il campo
               campo = new char[N_RIGHE, N_COLONNE];
                giocatoreCorrente = 'X';
                //Inizializzare matrice con valori predefiniti: '*'
                ClsForza4.InizializzaCampo(campo);
            //Grafica: visualizzazione matrice campo di gioco
                ClsForza4.VisualizzaCampo(campo);

                do // Interazione inserimento gettoni e controllo
                {
                    vittoria = false;
                    campoPieno = false;
                    colonna = ClsUtils.IntroduciNumero($"Giocatore {giocatoreCorrente}, scegli colonna (1-{N_COLONNE - 1}): ", 1, N_COLONNE);
                    if (campo[0, colonna - 1] == '*')
                    {
                        riga = ClsForza4.PosizionaGettone(campo, colonna - 1, giocatoreCorrente);
                        ClsForza4.VisualizzaCampo(campo);
                        //Controlla vittoria
                        vittoria = ClsForza4.ControllaVittoria(campo, giocatoreCorrente, riga, colonna - 1);
                        //Controlla campo pieno
                       campoPieno = ClsForza4.VerificaCampoPieno(campo);
                        //Cambio giocatore
                        giocatoreCorrente = giocatoreCorrente == 'X' ? '0' : 'X';
                    }
                    else
                    {
                        Console.WriteLine("Colonna piena. Riprova");
                    }
                } while (!vittoria && !campoPieno);
                giocatoreCorrente = giocatoreCorrente == 'X' ? '0' : 'X';
                Console.WriteLine(vittoria == true ? $"Vince Giocatore {giocatoreCorrente}" : "Campo Pieno: PAREGGIO!");

                Console.ReadKey(true);
            } while (true);
        }
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMain());
        }
    }
}
