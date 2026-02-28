using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentgradeappplication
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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void label8_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Parsing input from textboxes.
            double english = double.Parse(textBox1.Text);
            double math = double.Parse(textBox2.Text);
            double science = double.Parse(textBox3.Text);
            double filipino = double.Parse(textBox4.Text);
            double history = double.Parse(textBox5.Text);

            // Calculating the average
            double average = (english + math + science + filipino + history) / 5;

            // Determining pass/fail status
            string result = average >= 75 ? "passed" : "failed";

            // Displaying the result
            lbelresult.Text = "The student " + result + ".\n" +
                             "The general average of" + textBox1 + average.ToString("F2") + ".";
        }
    }
}


