using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Piattaforma_Di_Gioco
{
    public partial class Form6 : Form
    {
        public string usernameGiocatore = "UtenteSconosciuto";

        Stopwatch cronometro = new Stopwatch();

        int tempoObiettivoMs = 5000;
        bool inGioco = false;
        string file_punteggi;
        int punteggio = 0;

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            labelObiettivo.Text = "Obiettivo: 5.000 secondi";
            labelTempoAttuale.Text = "0.000 s";
            labelRisultato.Text = "";

            string cartellaDati = @"C:\cartellaDati";

            if (!Directory.Exists(cartellaDati))
            {
                Directory.CreateDirectory(cartellaDati);
            }

            file_punteggi = Path.Combine(cartellaDati, "file_punteggi.txt");

            if (!File.Exists(file_punteggi))
            {
                File.WriteAllText(file_punteggi, "");
            }
        }

        private void buttonStartStop_Click(object sender, EventArgs e)
        {
            if (inGioco == false)
            {
                inGioco = true;
                buttonStartStop.Text = "STOP!";
                labelRisultato.Text = "";

                cronometro.Reset();
                cronometro.Start();
                timerInterfaccia.Start();
            }
            else
            {
                inGioco = false;
                cronometro.Stop();
                timerInterfaccia.Stop();
                buttonStartStop.Text = "Riprova";

                long tempoEffettivoMs = cronometro.ElapsedMilliseconds;

                long differenza = Math.Abs(tempoObiettivoMs - tempoEffettivoMs);

                int puntiPersi = (int)(differenza / 2);
                punteggio = 100 - puntiPersi;

                if (punteggio < 0)
                {
                    punteggio = 0;
                }

                double secondiEsatti = tempoEffettivoMs / 1000.0;

                labelTempoAttuale.Text = secondiEsatti.ToString("0.000") + " s";

                labelRisultato.Text = $"Hai fermato a {secondiEsatti:0.000} secondi.\n" +
                                      $"Errore: {differenza} millisecondi.\n" +
                                      $"Punteggio: {punteggio} / 100";

                SalvaPunteggioMax();
            }
        }

        private void timerInterfaccia_Tick(object sender, EventArgs e)
        {
            double secondiCorrenti = cronometro.ElapsedMilliseconds / 1000.0;
            labelTempoAttuale.Text = secondiCorrenti.ToString("0.000") + " s";
        }

        private void SalvaPunteggioMax()
        {
            List<string> nuoveRighe = new List<string>();
            bool utenteTrovato = false;
            string gioco = "StopTimer";

            string[] righe = File.ReadAllLines(file_punteggi);
            foreach (string riga in righe)
            {
                if (string.IsNullOrWhiteSpace(riga)) continue;

                string[] dati = riga.Split(';');
                string utenteRiga = dati[0];
                string giocoRiga = dati[1];
                int recordVecchio = int.Parse(dati[2]);

                if (utenteRiga == usernameGiocatore && giocoRiga == gioco)
                {
                    utenteTrovato = true;
                    if (punteggio > recordVecchio)
                    {
                        nuoveRighe.Add($"{usernameGiocatore};{gioco};{punteggio}");
                    }
                    else
                    {
                        nuoveRighe.Add(riga);
                    }
                }
                else
                {
                    nuoveRighe.Add(riga);
                }
            }

            if (utenteTrovato == false)
            {
                nuoveRighe.Add($"{usernameGiocatore};{gioco};{punteggio}");
            }

            File.WriteAllLines(file_punteggi, nuoveRighe);
        }

        private void Form6_FormClosed(object sender, FormClosedEventArgs e)
        {
            SalvaPunteggioMax();
            Application.Exit();
        }
    }
}