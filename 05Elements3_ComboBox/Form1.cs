namespace _05Elements3_ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void processButton_Click(object sender, EventArgs e)
        {
            // TryParse: metin sayıya çevrilemezse hata fırlatmaz, false döner.
            if (!double.TryParse(number1MaskedTextBox.Text, out double number1) ||
                !double.TryParse(number2MaskedTextBox.Text, out double number2))
            {
                MessageBox.Show("Lütfen iki sayıyı da giriniz!", "Hata!");
                return;
            }

            string pickedOperator = operatorComboBox.Text;
            double result;

            if (pickedOperator == "-")
            {
                result = number1 - number2;
            }
            else if (pickedOperator == "+")
            {
                result = number1 + number2;
            }
            else if (pickedOperator == "/")
            {
                if (number2 == 0)
                {
                    MessageBox.Show("Bir sayı sıfıra bölünemez!", "Hata!");
                    return;
                }

                result = number1 / number2;
            }
            else if (pickedOperator == "*")
            {
                result = number1 * number2;
            }
            else
            {
                // return: operatör yoksa listeye sonuç eklemeden çık.
                MessageBox.Show("Lütfen bir operatör seçiniz!", "Hata!");
                return;
            }

            resultsListBox.Items.Add(result.ToString());
        }
    }
}
