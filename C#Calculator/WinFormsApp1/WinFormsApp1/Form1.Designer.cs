namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            CE = new Button();
            C_button = new Button();
            FirstNum = new Button();
            SecondBut = new Button();
            MinusBut = new Button();
            FourthNum = new Button();
            FifrthNum = new Button();
            Sixnum = new Button();
            MultBut = new Button();
            SevenNum = new Button();
            EightNum = new Button();
            DivideBut = new Button();
            button17 = new Button();
            ZeroNum = new Button();
            button19 = new Button();
            ResultBut = new Button();
            button3 = new Button();
            PlusBut = new Button();
            NineNum = new Button();
            thirdNum = new Button();
            NumBefore = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.None;
            textBox1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(9, 56);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.ScrollBars = ScrollBars.Horizontal;
            textBox1.Size = new Size(443, 51);
            textBox1.TabIndex = 0;
            textBox1.TabStop = false;
            textBox1.Text = "Число";
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(CE, 0, 0);
            tableLayoutPanel1.Controls.Add(C_button, 1, 0);
            tableLayoutPanel1.Controls.Add(FirstNum, 0, 1);
            tableLayoutPanel1.Controls.Add(SecondBut, 1, 1);
            tableLayoutPanel1.Controls.Add(MinusBut, 3, 1);
            tableLayoutPanel1.Controls.Add(FourthNum, 0, 2);
            tableLayoutPanel1.Controls.Add(FifrthNum, 1, 2);
            tableLayoutPanel1.Controls.Add(Sixnum, 2, 2);
            tableLayoutPanel1.Controls.Add(MultBut, 3, 2);
            tableLayoutPanel1.Controls.Add(SevenNum, 0, 3);
            tableLayoutPanel1.Controls.Add(EightNum, 1, 3);
            tableLayoutPanel1.Controls.Add(DivideBut, 3, 3);
            tableLayoutPanel1.Controls.Add(button17, 0, 4);
            tableLayoutPanel1.Controls.Add(ZeroNum, 1, 4);
            tableLayoutPanel1.Controls.Add(button19, 2, 4);
            tableLayoutPanel1.Controls.Add(ResultBut, 3, 4);
            tableLayoutPanel1.Controls.Add(button3, 2, 0);
            tableLayoutPanel1.Controls.Add(PlusBut, 3, 0);
            tableLayoutPanel1.Controls.Add(NineNum, 2, 3);
            tableLayoutPanel1.Controls.Add(thirdNum, 2, 1);
            tableLayoutPanel1.Location = new Point(12, 127);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(443, 419);
            tableLayoutPanel1.TabIndex = 1;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // CE
            // 
            CE.Location = new Point(3, 3);
            CE.Name = "CE";
            CE.Size = new Size(104, 76);
            CE.TabIndex = 0;
            CE.Text = "CE";
            CE.UseVisualStyleBackColor = true;
            CE.Click += button1_Click;
            // 
            // C_button
            // 
            C_button.Location = new Point(113, 3);
            C_button.Name = "C_button";
            C_button.Size = new Size(104, 77);
            C_button.TabIndex = 1;
            C_button.Text = "C";
            C_button.UseVisualStyleBackColor = true;
            C_button.Click += button2_Click;
            // 
            // FirstNum
            // 
            FirstNum.Location = new Point(3, 86);
            FirstNum.Name = "FirstNum";
            FirstNum.Size = new Size(104, 77);
            FirstNum.TabIndex = 4;
            FirstNum.Text = "1";
            FirstNum.UseVisualStyleBackColor = true;
            FirstNum.Click += DigitButton_Clibk;
            // 
            // SecondBut
            // 
            SecondBut.Location = new Point(113, 86);
            SecondBut.Name = "SecondBut";
            SecondBut.Size = new Size(104, 77);
            SecondBut.TabIndex = 5;
            SecondBut.Text = "2";
            SecondBut.UseVisualStyleBackColor = true;
            SecondBut.Click += DigitButton_Clibk;
            // 
            // MinusBut
            // 
            MinusBut.Location = new Point(333, 86);
            MinusBut.Name = "MinusBut";
            MinusBut.Size = new Size(107, 77);
            MinusBut.TabIndex = 7;
            MinusBut.Text = "-";
            MinusBut.UseVisualStyleBackColor = true;
            MinusBut.Click += OperationButton_Click;
            // 
            // FourthNum
            // 
            FourthNum.Location = new Point(3, 169);
            FourthNum.Name = "FourthNum";
            FourthNum.Size = new Size(104, 77);
            FourthNum.TabIndex = 8;
            FourthNum.Text = "4";
            FourthNum.UseVisualStyleBackColor = true;
            FourthNum.Click += DigitButton_Clibk;
            // 
            // FifrthNum
            // 
            FifrthNum.Location = new Point(113, 169);
            FifrthNum.Name = "FifrthNum";
            FifrthNum.Size = new Size(104, 77);
            FifrthNum.TabIndex = 9;
            FifrthNum.Text = "5";
            FifrthNum.UseVisualStyleBackColor = true;
            FifrthNum.Click += DigitButton_Clibk;
            // 
            // Sixnum
            // 
            Sixnum.Location = new Point(223, 169);
            Sixnum.Name = "Sixnum";
            Sixnum.Size = new Size(104, 77);
            Sixnum.TabIndex = 10;
            Sixnum.Text = "6";
            Sixnum.UseVisualStyleBackColor = true;
            Sixnum.Click += DigitButton_Clibk;
            // 
            // MultBut
            // 
            MultBut.Location = new Point(333, 169);
            MultBut.Name = "MultBut";
            MultBut.Size = new Size(107, 77);
            MultBut.TabIndex = 11;
            MultBut.Text = "*";
            MultBut.UseVisualStyleBackColor = true;
            MultBut.Click += OperationButton_Click;
            // 
            // SevenNum
            // 
            SevenNum.Location = new Point(3, 252);
            SevenNum.Name = "SevenNum";
            SevenNum.Size = new Size(104, 77);
            SevenNum.TabIndex = 12;
            SevenNum.Text = "7";
            SevenNum.UseVisualStyleBackColor = true;
            SevenNum.Click += DigitButton_Clibk;
            // 
            // EightNum
            // 
            EightNum.Location = new Point(113, 252);
            EightNum.Name = "EightNum";
            EightNum.Size = new Size(104, 77);
            EightNum.TabIndex = 13;
            EightNum.Text = "8";
            EightNum.UseVisualStyleBackColor = true;
            EightNum.Click += DigitButton_Clibk;
            // 
            // DivideBut
            // 
            DivideBut.Location = new Point(333, 252);
            DivideBut.Name = "DivideBut";
            DivideBut.Size = new Size(107, 77);
            DivideBut.TabIndex = 15;
            DivideBut.Text = "/";
            DivideBut.UseVisualStyleBackColor = true;
            DivideBut.Click += OperationButton_Click;
            // 
            // button17
            // 
            button17.Location = new Point(3, 335);
            button17.Name = "button17";
            button17.Size = new Size(104, 81);
            button17.TabIndex = 16;
            button17.Text = "button17";
            button17.UseVisualStyleBackColor = true;
            // 
            // ZeroNum
            // 
            ZeroNum.Location = new Point(113, 335);
            ZeroNum.Name = "ZeroNum";
            ZeroNum.Size = new Size(104, 81);
            ZeroNum.TabIndex = 17;
            ZeroNum.Text = "0";
            ZeroNum.UseVisualStyleBackColor = true;
            ZeroNum.Click += DigitButton_Clibk;
            // 
            // button19
            // 
            button19.Location = new Point(223, 335);
            button19.Name = "button19";
            button19.Size = new Size(104, 81);
            button19.TabIndex = 18;
            button19.Text = "button19";
            button19.UseVisualStyleBackColor = true;
            // 
            // ResultBut
            // 
            ResultBut.Location = new Point(333, 335);
            ResultBut.Name = "ResultBut";
            ResultBut.Size = new Size(107, 81);
            ResultBut.TabIndex = 19;
            ResultBut.Text = "=";
            ResultBut.UseVisualStyleBackColor = true;
            ResultBut.Click += ResultBut_Click;
            // 
            // button3
            // 
            button3.Location = new Point(223, 3);
            button3.Name = "button3";
            button3.Size = new Size(104, 77);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // PlusBut
            // 
            PlusBut.Location = new Point(333, 3);
            PlusBut.Name = "PlusBut";
            PlusBut.Size = new Size(107, 76);
            PlusBut.TabIndex = 3;
            PlusBut.Text = "+";
            PlusBut.UseVisualStyleBackColor = true;
            PlusBut.Click += OperationButton_Click;
            // 
            // NineNum
            // 
            NineNum.Location = new Point(223, 252);
            NineNum.Name = "NineNum";
            NineNum.Size = new Size(104, 77);
            NineNum.TabIndex = 14;
            NineNum.Text = "9";
            NineNum.UseVisualStyleBackColor = true;
            NineNum.Click += DigitButton_Clibk;
            // 
            // thirdNum
            // 
            thirdNum.Location = new Point(223, 86);
            thirdNum.Name = "thirdNum";
            thirdNum.Size = new Size(104, 77);
            thirdNum.TabIndex = 6;
            thirdNum.Text = "3";
            thirdNum.UseVisualStyleBackColor = true;
            thirdNum.Click += DigitButton_Clibk;
            // 
            // NumBefore
            // 
            NumBefore.Anchor = AnchorStyles.None;
            NumBefore.BackColor = SystemColors.ButtonFace;
            NumBefore.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NumBefore.ForeColor = SystemColors.AppWorkspace;
            NumBefore.ImageAlign = ContentAlignment.BottomRight;
            NumBefore.Location = new Point(15, 20);
            NumBefore.Name = "NumBefore";
            NumBefore.Size = new Size(437, 23);
            NumBefore.TabIndex = 2;
            NumBefore.TextAlign = ContentAlignment.MiddleRight;
            NumBefore.Click += NumBefore_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 558);
            Controls.Add(NumBefore);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button CE;
        private Button C_button;
        private Button FirstNum;
        private Button SecondBut;
        private Button MinusBut;
        private Button FourthNum;
        private Button FifrthNum;
        private Button Sixnum;
        private Button MultBut;
        private Button SevenNum;
        private Button EightNum;
        private Button DivideBut;
        private Button button17;
        private Button ZeroNum;
        private Button button19;
        private Button ResultBut;
        private Button button3;
        private Button PlusBut;
        private Button NineNum;
        private Button thirdNum;
        private Label NumBefore;
    }
}
