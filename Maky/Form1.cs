using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Maky
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // описываем переменные
            double x, y, result;

            // пытаемся преобразовать строку из textBox1.Text в число с плавающей точкой
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1 == false) // если возникла ошибка преобразования
            {
                // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return; // заканчиваем работу метода
            }

            // пытаемся преобразовать строку из textBox2.Text в число с плавающей точкой
            bool rez2 = double.TryParse(textBox2.Text, out y);
            if (rez2 == false) // если возникла ошибка преобразования
            {
                // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
                return; // заканчиваем работу метода
            }

            // вычисляем выражение (3 * x + 6 * Cos(y)) / 2
            result = (3 * x + 6 * Math.Cos(y)) / 2;

            // преобразуем результат в строку
            string resultStr = result.ToString();

            // выводим результат в textBox3 (было label2, но судя по коду используется textBox3)
            textBox3.Text = resultStr;

            return; // заканчиваем работу метода
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
