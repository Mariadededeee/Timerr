using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        int contador = 0;
        bool bandera;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            contador = int.Parse(textBox1.Text);
            label1.Text = contador.ToString();
            timer1.Start();
            if(contador!=0)textBox1.Visible = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            contador--;
            label1.Text = contador.ToString();
            textBox1.Text = contador.ToString();
            if (contador == 0)
            {
                timer1.Stop();
                MessageBox.Show("El temporizador finalizó");
                textBox1.Visible = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            contador = 0;
            label1.Text = contador.ToString();
            textBox1.Visible = true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
