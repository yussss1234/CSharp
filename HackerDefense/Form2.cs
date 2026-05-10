using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HackerDefense
{
    public partial class Form2 : Form
    {

        string file_utenti;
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

            file_utenti = Path.Combine(cartellaDati, "file_utenti.txt");

            if (!File.Exists(file_utenti))
            {

                File.WriteAllText(file_utenti, "");

            }

        }
        private void button1_Click(object sender, EventArgs e)
        {

            textBox2.UseSystemPasswordChar = !textBox2.UseSystemPasswordChar;
            textBox1.UseSystemPasswordChar = !textBox1.UseSystemPasswordChar;

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string username = textBox1.Text;
            string password = textBox2.Text;
            string confermaPassword = textBox3.Text;

            if (password != confermaPassword)
            {

                MessageBox.Show("Le password non coincidono!");

            }
            else
            {

                bool trovato = false;

                foreach (string utente in File.ReadAllLines(file_utenti))
                {

                    string[] informazioni = utente.Split(';');
                    string fUsername = informazioni[0];

                    if (username == fUsername)
                    {

                        MessageBox.Show("Nome utente gia presente!");
                        trovato = true;

                    }

                }

                if (trovato == false)
                {

                    string informazioni = $"{username};{password}";
                    File.AppendAllText(file_utenti, informazioni);

                    MessageBox.Show("Utente registrato correttamente");

                }

            }

        }

        private void label6_Click(object sender, EventArgs e)
        {

            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();

        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {

            Application.Exit();

        }
    }
}
