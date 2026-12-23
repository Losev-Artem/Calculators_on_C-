namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private double? firstNumber = 0;
        private string operation = "";
        private bool isNewNumber = true; //ну тобиш у нас это первое цифра или нет
        //private bool pressedEquals = false;
        //private double lastSecondNumber = 0; // запоминаем второе число для повторного =
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
        }
        private void DigitButton_Clibk(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = btn.Text;
                isNewNumber = false;
            }
            else
            {
                textBox1.Text += btn.Text;
            }
        }
        private void OperationButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            double val;
            if (double.TryParse(textBox1.Text, out val))
            {
                firstNumber = val;
                operation = btn.Text;
                isNewNumber = true;
                NumBefore.Text = textBox1.Text;
                textBox1.Text = "";
                //pressedEquals = false;
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void ResultBut_Click(object sender, EventArgs e)
        {
            double second_num;
            //if (pressedEquals)
            //{
            //    firstNumber = double.Parse(textBox1.Text);
            //}
            //// тут мне доработать надо
            if (double.TryParse(textBox1.Text, out second_num))
            {
                double result = 0;
                if (firstNumber == null)
                {
                    return;
                }
                switch (operation)
                {
                    case "+":
                        result = firstNumber.Value + second_num;
                        break;
                    case "-":
                        result = firstNumber.Value - second_num;
                        break;
                    case "*":
                        result = firstNumber.Value * second_num;
                        break;
                    case "/":
                        if (second_num == 0)
                        {
                            MessageBox.Show("Error by Dividing on zero");
                            isNewNumber = true;
                            return;
                        }
                        result = firstNumber.Value / second_num;
                        break;
                    default:
                        return;
                }
                textBox1.Text = result.ToString();
            }
            //pressedEquals = true;
            isNewNumber = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            firstNumber = null;
            operation = "";
            textBox1.Text = "0";
            isNewNumber = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            isNewNumber = true;
        }

        private void NumBefore_Click(object sender, EventArgs e)
        {

        }
    }
}
