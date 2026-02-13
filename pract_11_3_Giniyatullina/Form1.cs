using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pract_11_3_Giniyatullina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Robot robot1 = new Robot();
            Robot robot2 = new Robot();
            Robot robot3 = new Robot();
            Random rn = new Random();
            int b = rn.Next(0, 100);
            robot1.Min(b);
            robot1.kollife = Convert.ToInt32(textBox1.Text);
            label4.Text = "Количество жизней робота1 в начале игры " + robot1.kollife;
            robot2.kollife = Convert.ToInt32(textBox2.Text);
            label5.Text = "Количество жизней робота2 в начале игры " + robot2.kollife;
            robot3.kollife = Convert.ToInt32(textBox3.Text);
            label6.Text = "Количество жизней робота3 в начале игры " + robot3.kollife;
            int a = robot1.kollife;
            robot1.Min(robot1.kollife);
            label4.Text = "Количество жизней робота1 в конце игры " +
            Convert.ToString(robot1.getlife());
            robot2.kol(a, robot1.kollife);
            label5.Text = "Количество жизней робота2 в конце игры " +
            Convert.ToString(robot2.getlife());
            robot3.kol(a, robot1.kollife);
            label6.Text = "Количество жизней робота3 в конце игры " +
            Convert.ToString(robot3.getlife());
        }
    }
}
