namespace HackerDefense
{
    public partial class Form1 : Form
    {

        string file_utenti;
        string file_minacce;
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

            file_utenti = Path.Combine(cartellaDati, "file_utenti.txt");

            if (!File.Exists(file_utenti))
            {

                File.WriteAllText(file_utenti, "");

            }

            file_minacce = Path.Combine(cartellaDati, "file_minacce.txt");

            if (!File.Exists(file_minacce))
            {

                File.WriteAllText(file_minacce, "firewall;10" +
                    "antivirus;8" +
                    "criptografia;12" +
                    "botnet;5" +
                    "malware;6");

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            textBox2.UseSystemPasswordChar = !textBox2.UseSystemPasswordChar;

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string username = textBox1.Text;
            string password = textBox2.Text;

            foreach (string utente in File.ReadAllLines(file_utenti))
            {

                string[] informazioni = utente.Split(';');
                string fUsername = informazioni[0];
                string fPassword = informazioni[1];

                if (username == fUsername && password == fPassword)
                {

                    MessageBox.Show("Accesso avvenuto con successo");

                    Form3 f3 = new Form3();
                    f3.utente = username;
                    f3.Show();
                    this.Hide();

                }
                else
                {

                    if (username == fUsername && password != fPassword)
                    {

                        MessageBox.Show("Password sbagliata!");
                        textBox2.Clear();

                    }
                    else
                    {

                        MessageBox.Show("Nome utente inesistente!");
                        textBox1.Clear();
                        textBox2.Clear();

                    }

                }

            }

        }
        private void label5_Click(object sender, EventArgs e)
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
