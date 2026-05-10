using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace HackerDefense
{
    public partial class Form3 : Form
    {
        Random rnd = new Random();
        public string utente = "UtenteSconosciuto"; // Valore di default per sicurezza

        string file_minacce;
        string file_punteggi; // Aggiunto per salvare i record separatamente dalle parole!

        int tempoRimasto;
        int vite = 3;
        int punti = 0;
        string parola;
        int tempoIniziale;

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // 1. Creazione cartella
            string cartellaDati = @"C:\cartellaDati";
            if (!Directory.Exists(cartellaDati))
            {
                Directory.CreateDirectory(cartellaDati);
            }

            // 2. Creazione file minacce (corretto con l'Array di stringhe!)
            file_minacce = Path.Combine(cartellaDati, "file_minacce.txt");
            if (!File.Exists(file_minacce))
            {
                string[] minacceIniziali = {
                    "firewall;10",
                    "antivirus;8",
                    "criptografia;12",
                    "botnet;5",
                    "malware;6"
                };
                File.WriteAllLines(file_minacce, minacceIniziali);
            }

            // 3. Creazione file punteggi
            file_punteggi = Path.Combine(cartellaDati, "file_punteggi.txt");
            if (!File.Exists(file_punteggi))
            {
                File.WriteAllText(file_punteggi, "");
            }

            // Imposto subito la label iniziale
            label2.Text = $"Vite: {vite}, Punti: {punti}";
        }

        // METODO PERSONALIZZATO: Estrae una nuova parola e avvia il timer.
        // Lo richiamiamo ogni volta che serve senza dover riscrivere tutto il codice!
        private void CaricaNuovaParola()
        {
            string[] righe = File.ReadAllLines(file_minacce);
            int nCasuale = rnd.Next(0, righe.Length);
            string[] riga = righe[nCasuale].Split(';');

            parola = riga[0];
            tempoRimasto = int.Parse(riga[1]);
            tempoIniziale = tempoRimasto;

            label3.Text = $"Parola da digitare: {parola}";
            label4.Text = $"Tempo rimanente: {tempoRimasto}";

            timer1.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Inizio Partita
            button1.Enabled = false;
            button2.Enabled = true;
            textBox1.Enabled = true;

            punti = 0;
            vite = 3;
            label2.Text = $"Vite: {vite}, Punti: {punti}";

            // Chiamo il metodo personalizzato
            CaricaNuovaParola();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string parolaInserita = textBox1.Text;

            // Controllo "a prova di stupido" (Perfetto!)
            if (parolaInserita.ToLower().Trim() == parola.ToLower().Trim())
            {
                timer1.Stop();

                // Calcolo e AGGIUNTA dei punti (tempoRimasto è il tempo che hai risparmiato)
                int puntiGuadagnati = parola.Length + tempoRimasto;
                punti += puntiGuadagnati;

                // Aggiorno l'interfaccia
                label2.Text = $"Vite: {vite}, Punti: {punti}";
                textBox1.Clear();

                // Chiamo il metodo per passare alla parola successiva
                CaricaNuovaParola();
            }
            else
            {
                // Errore: pulisco la casella per farlo riprovare in fretta
                textBox1.Clear();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tempoRimasto--;

            if (tempoRimasto > 0)
            {
                label4.Text = $"Tempo rimanente: {tempoRimasto}";
            }
            else
            {
                // IL TEMPO È SCADUTO
                timer1.Stop();
                vite--;
                label2.Text = $"Vite: {vite}, Punti: {punti}";

                if (vite > 0)
                {
                    // Ha ancora vite! Svuoto la TextBox e carico una nuova parola
                    MessageBox.Show("Hai perso una vita! Attento al prossimo attacco.", "Attenzione");
                    textBox1.Clear();
                    CaricaNuovaParola();
                }
                else
                {
                    // Le vite sono a 0: GAME OVER
                    button1.Enabled = true;
                    button2.Enabled = false;
                    textBox1.Enabled = false;

                    MessageBox.Show($"GAME OVER!\nHai totalizzato: {punti} punti.", "Fine Partita");

                    SalvaPunteggioFinale();
                }
            }
        }

        // METODO PERSONALIZZATO: Gestisce il salvataggio del record nel file punteggi
        private void SalvaPunteggioFinale()
        {
            List<string> nuoveRighe = new List<string>();
            bool utenteTrovato = false;
            string gioco = "HackerDefense";

            string[] righe = File.ReadAllLines(file_punteggi);
            foreach (string riga in righe)
            {
                // Salto le righe vuote per evitare crash
                if (string.IsNullOrWhiteSpace(riga)) continue;

                string[] dati = riga.Split(';');
                string utenteRiga = dati[0];
                string giocoRiga = dati[1];
                int recordVecchio = int.Parse(dati[2]);

                if (utenteRiga == utente && giocoRiga == gioco)
                {
                    utenteTrovato = true;
                    if (punti > recordVecchio)
                    {
                        // Nuovo record!
                        nuoveRighe.Add($"{utente};{gioco};{punti}");
                    }
                    else
                    {
                        // Record vecchio mantenuto
                        nuoveRighe.Add(riga);
                    }
                }
                else
                {
                    // Altri giochi o altri utenti
                    nuoveRighe.Add(riga);
                }
            }

            if (utenteTrovato == false)
            {
                // Prima volta che gioca a HackerDefense
                nuoveRighe.Add($"{utente};{gioco};{punti}");
            }

            // Scrivo fisicamente le righe aggiornate nel file corretto
            File.WriteAllLines(file_punteggi, nuoveRighe);
        }
    }
}