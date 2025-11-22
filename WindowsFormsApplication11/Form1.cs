using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnComputer_Click(object sender, EventArgs e)
        {
            double num1, num2, num3;

            if (double.TryParse(txtQuiz1.Text, out num1) && double.TryParse(txtQuiz2.Text, out num2) && double.TryParse(txtQuiz3.Text, out num3))
            {
                double result = (num1 + num2 + num3) / 3;
                MessageBox.Show($"Your computed grade is: {result}");
            }

            else
            {
                MessageBox.Show("Enter a valid number please");
                
            }
        }
    }
}
