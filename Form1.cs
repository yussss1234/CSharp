using System.Xml.Linq;

namespace Piattaforma_Di_Gioco
{
    public partial class Form1 : Form
    {

        List<Utente> utenti = new List<Utente>();
        bool flagPassword = true;
        string file_utenti = "";

        public Form1()
        {

            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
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
            string conferma_password = textBox3.Text;

            if (username.Length < 6 || username.Contains(" "))
            {

                MessageBox.Show("L'username deve essere di almeno 6 caratteri e non deve contenere spazi!");
                return;

            }

            if (password.Length < 8 || password.Contains(" "))
            {

                MessageBox.Show("La password deve essere di almeno 8 caratteri e non deve contenere spazi!");
                return;

            }

            if (password != conferma_password)
            {

                MessageBox.Show("Le password non coincidono!");
                return;

            }

            bool trovato = false;

            foreach (string utente in File.ReadAllLines(file_utenti))
            {

                string[] informazioni = utente.Split(';');
                string fName = informazioni[0];
                string fPassword = informazioni[1];

                if (fName == username)
                {

                    trovato = true;
                    MessageBox.Show("Nome utente già presente");

                }
            }

            if (trovato == false)
            {

                Utente temp = new Utente(username, password);

                string informazioni = $"{username};{password}";
                File.AppendAllText(file_utenti, informazioni + Environment.NewLine);

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                MessageBox.Show("Utente registrato correttamente!");

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (flagPassword == true)
            {

                flagPassword = false;

                textBox2.UseSystemPasswordChar = false;
                textBox3.UseSystemPasswordChar = false;

            }
            else
            {

                flagPassword = true;

                textBox2.UseSystemPasswordChar = true;
                textBox3.UseSystemPasswordChar = true;

            }

        }

        private void label6_Click(object sender, EventArgs e)
        {

            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();

        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
