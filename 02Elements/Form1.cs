namespace _02Elements
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); //call
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void girisYapButton_Click(object sender, EventArgs e)
        {
string mail = mailTextBox.Text;
           string istenenMail = "admin@gmail.com";
            if(mail == istenenMail)
            {
                sonucLabel.Text = "Giriş Başarılı";
            }
            else
            {
                sonucLabel.Text = "Giriş Başarısız";
                MessageBox.Show("Giriş Başarısız");
            }

        }
    }
}
