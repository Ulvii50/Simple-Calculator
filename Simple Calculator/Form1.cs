namespace Simple_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maskedTextBox1.Text))
            {
                MessageBox.Show("1-ci Ədəd Daxil Edilməyib", "Xəta");
                return;
            }


            if (string.IsNullOrWhiteSpace(maskedTextBox2.Text))
            {
                MessageBox.Show("2- ci Ədəd Daxil Edilməyib", "Xəta");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Əməliyyat Seçilməyib!", "Xəta");
                return;
            }


            double num1 = double.Parse(maskedTextBox1.Text);
            double num2 = double.Parse(maskedTextBox2.Text);
            double result = 0;
            char operation = Convert.ToChar(comboBox1.SelectedItem);

            switch (operation)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case 'x':
                    result = num1 * num2;
                    break;
                case '÷':
                    if (num2 == 0)
                    {
                        MessageBox.Show("Sifira Bolmel Olmaz", "Xeta");
                        return;
                    }
                        
                    else
                        result = num1 / num2;
                    break;

            }

            listBox1.Items.Add(num1 + " " + operation + " " + num2 +  " = " + result);
                
        }
    }
}
