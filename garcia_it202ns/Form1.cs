using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace garcia_it202ns
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
          
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);


            double AbsolutValue1 = Math.Abs(num1);
            double AbsolutValue2 = Math.Abs(num2);
            double AbsolutValue3 = Math.Abs(num3);
            double AbsolutValue4 = Math.Abs(num4);
            double AbsolutValue5 = Math.Abs(num5);

            double SquareRoot1 = Math.Round(AbsolutValue1);
            double SquareRoot2 = Math.Round(AbsolutValue2);
            double SquareRoot3 = Math.Round(AbsolutValue3);
            double SquareRoot4 = Math.Round(AbsolutValue4);
            double SquareRoot5 = Math.Round(AbsolutValue5);

            double FloorValue1 = Math.Floor(num1);
            double FloorValue2 = Math.Floor(num2);
            double FloorValue3 = Math.Floor(num3);
            double FloorValue4 = Math.Floor(num4);
            double FloorValue5 = Math.Floor(num5);

            double Max = Math.Max(num1, Math.Max(num2, Math.Max(num3, Math.Max(num4, num5))));
            double Min = Math.Max(num1, Math.Max(num2, Math.Max(num3, Math.Max(num4, num5))));

            lblResults.Text = $"Absolute Value: {AbsolutValue1}, {AbsolutValue2}, {AbsolutValue3}, {AbsolutValue4}, {AbsolutValue5}\n" +
                $"Square Roots: {SquareRoot1}, {SquareRoot2}, {SquareRoot3}, {SquareRoot4}, {SquareRoot5}\n" +
                $"Floor Values: {FloorValue1}, {FloorValue2}, {FloorValue3}, {FloorValue4}, {FloorValue5}\n" +
                $"Maximum Value: {Max}\n" +
                $"Minumum Value: {Min}";

        }


        private void buttonExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            txtBox1.Focus();


            lblResults.Text = "";
            textBox1 .Focus();
        }
    }
}
