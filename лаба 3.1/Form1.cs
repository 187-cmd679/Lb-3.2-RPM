using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace лаба_3._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double y, x, a;
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите пожалуйста данные А и Х", "Ошибка ввода данных", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            try
            {
                a = Convert.ToDouble(textBox1.Text);
                x = Convert.ToDouble(textBox2.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные числовые значения!", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (checkBox1.Checked)
            {
                if (radioButton1.Checked)
                {
                    y = (x + 1) / Math.Pow((Math.Abs(x) + 2), 3);
                }
                else if (radioButton2.Checked)
                {
                    y = Math.Exp(x) + Math.Cos(x + 2);
                }
                else if (radioButton3.Checked)
                {
                    y = 3 * Math.Log(Math.Pow(Math.Pow(Math.Sin(x + 2), 2), 1.0 / 5.0));
                }
                else
                {
                    MessageBox.Show("Выберите функцию для вычисления", "Ошибка выбора", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                if (x <= 0)
                {
                    y = (x + 1) / Math.Pow((Math.Abs(x) + 2), 3);
                }
                else if (x > 0 && x <= a)
                {
                    y = Math.Exp(x) + Math.Cos(x + 2);
                }
                else
                {
                    y = 3 * Math.Log(Math.Pow(Math.Pow(Math.Sin(x + 2), 2), 1.0 / 5.0));
                }
            }
            textBox3.Text = y.ToString();
        }




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            int l, t, k; bool a = true; String str; str = textBox1.Text;
            l = str.Length;
            k = str.Length;
            t = str.Length;
            t=0; 
            k = 0;
            if(str[t]=='-') t++; 
            if(str[t]==',') a=false; while(t<l) 
            {
                if ( str [t] == ',') 
                {
                    if (t == l - 1 || k > 0) a = false; k++;
                }
                else if(str[t]<'0' || str[t]>'9') a=false; t++;
            }
            if (a == false)
            {
                MessageBox.Show("параметр А не является числом", "Ошибка ввода данных", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.textBox1.Focus(); 
            }

        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            int l, t, k; bool a = true; String str; str = textBox2.Text;
            l = str.Length;
            k = str.Length;
            t = str.Length;
            t=0; 
            k = 0;
            if(str[t]=='-') t++; 
            if(str[t]==',') a=false; while(t<l) 
            {
                if (str[t] == ',')
                {
                    if (t == l - 1 || k > 0) a = false; k++;
                }
                else if (str[t] < '0' || str[t] > '9') a = false; t++;
            }
            if (a == false)
            {
                MessageBox.Show("параметр Х не является числом", "Ошибка ввода данных", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.textBox2.Focus(); 
            }

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            textBox3.Text = "";
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            textBox3.Text = "";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.Enabled = checkBox1.Checked;
            radioButton2.Enabled = checkBox1.Checked;
            radioButton3.Enabled = checkBox1.Checked;
        }
        private void radioButton_Click ( object sender, EventArgs e)
        {
            textBox3.Text = "";
        }
    }
}
