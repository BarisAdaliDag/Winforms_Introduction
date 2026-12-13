namespace _04Elements2_RadioButton
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void kaydetButton_Click(object sender, EventArgs e)
        {
            // Metot içinde tanımlı: her tıklamada sıfırdan başlar.
            string totalString = string.Empty;

            // RadioButton: gruptan sadece biri seçilebilir, bu yüzden if / else if / else
            if (erkekRadioButton.Checked)
            {
                totalString += "Cinsiyet: Erkek\n";
            }
            else if (kadinRadioButton.Checked)
            {
                totalString += "Cinsiyet: Kadın\n";
            }
            else
            {
                totalString += "Cinsiyet: Diğer\n";
            }

            // CheckBox: birden fazlası seçilebilir, bu yüzden her biri ayrı if
            if (teknolojiCheckBox.Checked)
            {
                totalString += "- Teknoloji\n";
            }

            if (muzikCheckBox.Checked)
            {
                totalString += "- Müzik\n";
            }

            if (sporCheckBox.Checked)
            {
                totalString += "- Spor\n";
            }

            MessageBox.Show(totalString, "- Genel Bilgilendirme -");
        }
    }
}
