using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NameToBinary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {



        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = 0;
            if (textBox2.Text != "")
                textBox2.Clear();

            foreach (char c in textBox1.Text)
            {

          num= (int)c;

               textBox2.Text+= Convert.ToString(num, 2)+" ";


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (textBox2.Text == textBox1.Text)
                textBox2.Clear();
          string[] arr=textBox2.Text.Split(' ');
            textBox2.Clear();
            foreach (string n  in arr)
            {
              
                if (n != "")
                {




                    int num = Convert.ToInt32(n, 2);

                    char ch = (char)num;
                    textBox2.Text += ch;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }
    }
}
