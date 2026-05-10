using System;
using System.Windows.Forms;

namespace Piattaforma_Di_Gioco
{
    public partial class Form3 : Form
    {

        public string utenteLoggato = "UtenteSconosciuto";

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Wordle
            Form4 f4 = new Form4();
            f4.usernameGiocatore = this.utenteLoggato; 
            f4.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Speed clicker
            Form5 f5 = new Form5();
            f5.usernameGiocatore = this.utenteLoggato; 
            f5.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Stop timer
            Form6 f6 = new Form6();
            f6.usernameGiocatore = this.utenteLoggato; 
            f6.Show();
            this.Hide();
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}