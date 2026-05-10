using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Piattaforma_Di_Gioco
{
    public partial class Form2 : Form
    {
        bool flagPassword = true;
        string file_utenti = "";

        public Form2()
        {

            InitializeComponent();

        }

        private void Form2_Load(object sender, EventArgs e)
        {

            string cartellaDati = @"C:\cartellaDati";

            if (!Directory.Exists(cartellaDati))
            {

                Directory.CreateDirectory(cartellaDati);

            }

            file_utenti = Path.Combine(cartellaDati, "utenti.txt");

            if (!File.Exists(file_utenti))
            {

                File.WriteAllText(file_utenti, "");

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string username = textBox1.Text;
            string password = textBox2.Text;

            bool trovato = false;

            foreach (string utente in File.ReadAllLines(file_utenti))
            {

                string[] informazioni = utente.Split(';');
                string fName = informazioni[0];
                string fPass = informazioni[1];

                if (fName == username)
                {

                    trovato = true;
                    MessageBox.Show("Nome utente Trovato");

                    if (fPass == password)
                    {

                        Form3 f3 = new Form3();
                        f3.utenteLoggato = username;
                        f3.Show();
                        this.Hide();

                    }
                    else
                    {

                        MessageBox.Show($"La password è sbagliata {fPass}");

                    }

                }
            }

            if (trovato == false)
            {

                textBox1.Clear();
                textBox2.Clear();

                MessageBox.Show("Utentente non trovato!");

            }

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (flagPassword == true)
            {

                flagPassword = false;

                textBox2.UseSystemPasswordChar = false;

            }
            else
            {

                flagPassword = true;

                textBox2.UseSystemPasswordChar = true;

            }

        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
