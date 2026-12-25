using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private double? firstNumber = 0;
        private string operation = "";
        private bool isNewNumber = true; //ну тобиш у нас это первое цифра или нет
        private bool pressedEquals = false;
        private double lastSecondNumber = 0; // запоминаем второе число для повторного =
        bool zapytay = true;
        bool SunTheme = true;
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
            InitialateFormWithPaint();

        }
        private void InitialateFormWithPaint()
        {
            Button[] numButtons = {
        ZeroNum, FirstNum, SecondBut, thirdNum, FourthNum,
        FifrthNum, Sixnum, SevenNum, EightNum, NineNum,
        PlusMinusBut, doubleNum
    };

            Button[] opButtons = {
        CE, C_button, button3,
        PlusBut, MinusBut, MultBut, DivideBut, ThemeBut
    };
            ThemeBut.BackgroundImage = Properties.Resources.b80b75dae38f9e5e6891a2eca71df910;

            this.BackColor = Color.FromArgb(32, 32, 32);
            tableLayoutPanel1.BackColor = Color.FromArgb(32, 32, 32);

            textBox1.BackColor = Color.FromArgb(32, 32, 32);
            textBox1.ForeColor = Color.White;

            NumBefore.BackColor = Color.FromArgb(32, 32, 32);
            NumBefore.ForeColor = Color.DarkGray;

            foreach (Button btn in numButtons)
            {
                btn.BackColor = Color.FromArgb(59, 59, 59);
                btn.ForeColor = Color.White;
            }

            foreach (Button btn in opButtons)
            {
                btn.BackColor = Color.FromArgb(50, 50, 50);
                btn.ForeColor = Color.White;
            }

            ResultBut.BackColor = Color.FromArgb(76, 194, 255);
            ResultBut.ForeColor = Color.Black;
            SunTheme = false;

        }

        private void DigitButton_Clibk(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = btn.Text;
                zapytay = true;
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
                zapytay = true;
                NumBefore.Text = textBox1.Text;
                textBox1.Text = "";
                pressedEquals = false;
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
            double currentNumber;
            if (!double.TryParse(textBox1.Text, out currentNumber))
            {
                return;
            }

            double secondNum;
            if (!pressedEquals)
            {
                secondNum = currentNumber;
                lastSecondNumber = secondNum;
                pressedEquals = true;
            }
            else
            {
                firstNumber = currentNumber;
                secondNum = lastSecondNumber;
            }

            double result = 0;
            switch (operation)
            {
                case "+":
                    result = firstNumber.Value + secondNum;
                    break;
                case "-":
                    result = firstNumber.Value - secondNum;
                    break;
                case "*":
                    result = firstNumber.Value * secondNum;
                    break;
                case "/":
                    if (secondNum == 0)
                    {
                        MessageBox.Show("Error by Dividing on zero");
                        isNewNumber = true;
                        zapytay = true;
                        return;
                    }
                    result = firstNumber.Value / secondNum;
                    break;
                default:
                    return;
            }

            textBox1.Text = result.ToString();
            zapytay = true;
            isNewNumber = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            NumBefore.Text = "";
            firstNumber = null;
            operation = "";
            textBox1.Text = "0";
            isNewNumber = true;
            zapytay = true;
            pressedEquals = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            isNewNumber = true;
            zapytay = true;
        }

        private void NumBefore_Click(object sender, EventArgs e)
        {

        }

        private void doubleNum_Click(object sender, EventArgs e)
        {
            if (zapytay)
            {
                isNewNumber = false;
                zapytay = false;
                if (textBox1.Text.Length == 0)
                {
                    textBox1.Text = "0,";
                    return;
                }
                textBox1.Text += ",";
            }
            return;
        }

        private void PlusMinusBut_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "0")
            {
                if (!textBox1.Text.Contains("-"))
                {
                    string text = "-" + textBox1.Text;
                    textBox1.Text = text;
                }
                else
                {
                    textBox1.Text = textBox1.Text.Substring(1);

                }
            }
        }

        private void ThemeBut_Click(object sender, EventArgs e)
        {
            Button[] numButtons = {
        ZeroNum, FirstNum, SecondBut, thirdNum, FourthNum,
        FifrthNum, Sixnum, SevenNum, EightNum, NineNum,
        PlusMinusBut, doubleNum
    };

            Button[] opButtons = {
        CE, C_button, button3,
        PlusBut, MinusBut, MultBut, DivideBut, ThemeBut
    };

            if (SunTheme)
            {
                ThemeBut.BackgroundImage = Properties.Resources.b80b75dae38f9e5e6891a2eca71df910;

                this.BackColor = Color.FromArgb(32, 32, 32);
                tableLayoutPanel1.BackColor = Color.FromArgb(32, 32, 32);

                textBox1.BackColor = Color.FromArgb(32, 32, 32);
                textBox1.ForeColor = Color.White;

                NumBefore.BackColor = Color.FromArgb(32, 32, 32);
                NumBefore.ForeColor = Color.DarkGray;

                foreach (Button btn in numButtons)
                {
                    btn.BackColor = Color.FromArgb(59, 59, 59);
                    btn.ForeColor = Color.White;
                }

                foreach (Button btn in opButtons)
                {
                    btn.BackColor = Color.FromArgb(50, 50, 50);
                    btn.ForeColor = Color.White;
                }

                ResultBut.BackColor = Color.FromArgb(76, 194, 255);
                ResultBut.ForeColor = Color.Black;

                SunTheme = false;
            }
            else
            {
                ThemeBut.BackgroundImage = Properties.Resources.c8c8c1d26afcbb02dde685a2634b1d7e;

                this.BackColor = Color.FromArgb(243, 243, 243);
                tableLayoutPanel1.BackColor = Color.FromArgb(243, 243, 243);

                textBox1.BackColor = Color.FromArgb(243, 243, 243);
                textBox1.ForeColor = Color.Black;

                NumBefore.BackColor = Color.FromArgb(243, 243, 243);
                NumBefore.ForeColor = Color.DimGray;

                foreach (Button btn in numButtons)
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.Black;
                }

                foreach (Button btn in opButtons)
                {
                    btn.BackColor = Color.FromArgb(249, 249, 249);
                    btn.ForeColor = Color.Black;
                }

                ResultBut.BackColor = Color.FromArgb(0, 103, 192);
                ResultBut.ForeColor = Color.White;

                SunTheme = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double temp;
            if (double.TryParse(textBox1.Text , out temp))
            {
                double result = temp * temp;
                textBox1.Text = result.ToString();
                zapytay = true;
                isNewNumber = true;
            }
        }
    }
}
