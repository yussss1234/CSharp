using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Piattaforma_Di_Gioco
{
    public partial class Form4 : Form
    {
        string file_parole;
        string file_punteggi;

        public string usernameGiocatore = "UtenteSconosciuto";

        List<string> dizionario = new List<string>();
        string parolaSegreta = "";
        int tentativiRimasti = 6;
        int punteggio = 0;
        Random rnd = new Random();

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string cartellaDati = @"C:\cartellaDati";

            if (!Directory.Exists(cartellaDati))
            {
                Directory.CreateDirectory(cartellaDati);
            }

            file_parole = Path.Combine(cartellaDati, "file_parole.txt");

            if (!File.Exists(file_parole))
            {
                File.WriteAllText(file_parole, "");
            }

            file_punteggi = Path.Combine(cartellaDati, "file_punteggi.txt");

            if (!File.Exists(file_punteggi))
            {
                File.WriteAllText(file_punteggi, "");
            }

            string testoIntero = File.ReadAllText(file_parole);
            string[] paroleSeparate = testoIntero.Split(';');

            foreach (string parola in paroleSeparate)
            {
                if (!string.IsNullOrWhiteSpace(parola))
                {
                    dizionario.Add(parola.ToLower().Trim());
                }
            }

            IniziaNuovaParola();
        }

        private void IniziaNuovaParola()
        {
            if (dizionario.Count == 0)
            {
                MessageBox.Show("Errore: Il file delle parole è vuoto! Aggiungi qualche parola nel txt.");
                return;
            }

            int indiceCasuale = rnd.Next(0, dizionario.Count);
            parolaSegreta = dizionario[indiceCasuale];

            tentativiRimasti = 6;
            listBox1.Items.Clear();
            AggiornaInterfaccia();
        }

        private void AggiornaInterfaccia()
        {
            labelPunti.Text = "Punteggio: " + punteggio;
            labelTentativi.Text = "Tentativi rimasti: " + tentativiRimasti;
            textBox1.Clear();
        }

        private void buttonIndovina_Click(object sender, EventArgs e)
        {
            string tentativo = textBox1.Text.ToLower().Trim();

            if (tentativo.Length != parolaSegreta.Length)
            {
                MessageBox.Show($"Devi inserire una parola di {parolaSegreta.Length} lettere!");
                return;
            }

            if (tentativo == parolaSegreta)
            {
                punteggio += 10;
                MessageBox.Show("Esatto! Hai indovinato. Passiamo alla prossima parola!");
                IniziaNuovaParola();
                return;
            }

            tentativiRimasti--;

            string suggerimento = "";
            for (int i = 0; i < parolaSegreta.Length; i++)
            {
                if (tentativo[i] == parolaSegreta[i])
                {
                    suggerimento += tentativo[i].ToString().ToUpper() + "(V) ";
                }
                else if (parolaSegreta.Contains(tentativo[i]))
                {
                    suggerimento += tentativo[i].ToString().ToLower() + "(G) ";
                }
                else
                {
                    suggerimento += "_ ";
                }
            }

            listBox1.Items.Add($"{tentativo}   --->   {suggerimento}");
            AggiornaInterfaccia();

            if (tentativiRimasti == 0)
            {
                MessageBox.Show($"Hai esaurito i tentativi! La parola era: {parolaSegreta}.\nPartita terminata. Punteggio finale: {punteggio}");

                SalvaPunteggioMax();
                this.Close();
            }
        }

        private void SalvaPunteggioMax()
        {
            List<string> nuoveRighe = new List<string>();
            bool utenteTrovato = false;
            string gioco = "Wordle";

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

        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            SalvaPunteggioMax();
            Application.Exit();
        }
    }
}