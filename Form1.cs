using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace line_algoritm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            textBoxA.Text = "0,1";
            textBoxB.Text = "2,4";
            textBoxX.Text = "-0,3";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxA.Text);
                double b = Convert.ToDouble(textBoxB.Text);
                double x = Convert.ToDouble(textBoxX.Text);

                if (x == 0)
                {
                    MessageBox.Show("Ошибка: x не должен быть равен 0, так как в формуле есть деление на x².");
                    return;
                }

                if (b < 0)
                {
                    MessageBox.Show("Ошибка: b не должен быть меньше 0, так как в формуле есть √b.");
                    return;
                }

                double y = (a * x - Math.Sqrt(b)) / (5.7 * (x * x + b * b))
                           - ((Math.Abs(x + b) + a * a) / (x * x))
                           * Math.Pow(Math.Tan(b), 2);

                labelResult.Text = "y = " + y.ToString("F6");
            }
            catch
            {
                MessageBox.Show("Введите корректные числовые значения.");
            }
        }
    }
}