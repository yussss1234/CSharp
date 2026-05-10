using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Piattaforma_Di_Gioco
{
    public partial class Form5 : Form
    {
        public string usernameGiocatore = "UtenteSconosciuto";

        int punteggio = 0;
        int tempoRimasto = 30;
        Random rnd = new Random();
        string file_punteggi;

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

            labelPunti.Text = "Punteggio: 0";
            labelTempo.Text = "Tempo: 30";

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

        private void buttonInizio_Click(object sender, EventArgs e)
        {

            punteggio = 0;
            tempoRimasto = 30;
            labelPunti.Text = "Punteggio: " + punteggio;
            labelTempo.Text = "Tempo: " + tempoRimasto;

            buttonInizio.Enabled = false;
            buttonBersaglio.Enabled = true;

            SpostaBersaglio();

            timerGioco.Start();
        }

        private void buttonBersaglio_Click(object sender, EventArgs e)
        {
            punteggio += 2;
            labelPunti.Text = "Punteggio: " + punteggio;

            SpostaBersaglio();

        }

        private void SpostaBersaglio()
        {
            int maxX = this.ClientSize.Width - buttonBersaglio.Width;
            int maxY = this.ClientSize.Height - buttonBersaglio.Height;

            int minY = 80;

            int casualeX = rnd.Next(0, maxX);
            int casualeY = rnd.Next(minY, maxY);

            buttonBersaglio.Location = new Point(casualeX, casualeY);
        }

        private void timerGioco_Tick(object sender, EventArgs e)
        {
            tempoRimasto--;
            labelTempo.Text = "Tempo: " + tempoRimasto;

            if (tempoRimasto <= 0)
            {
                timerGioco.Stop();
                buttonBersaglio.Enabled = false;
                buttonInizio.Enabled = true;

                SalvaPunteggioMax();

                MessageBox.Show($"Tempo scaduto!\nHai totalizzato {punteggio} punti.", "Fine Partita");
            }
        }

        private void SalvaPunteggioMax()
        {
            List<string> nuoveRighe = new List<string>();
            bool utenteTrovato = false;
            string gioco = "SpeedClicker";         

            string[] righe = File.ReadAllLines(file_punteggi);
            foreach (string riga in righe)
            {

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

        private void Form5_FormClosed(object sender, FormClosedEventArgs e)
        {
            SalvaPunteggioMax();
            Application.Exit();
        }
    }
}