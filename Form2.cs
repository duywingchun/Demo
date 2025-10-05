using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (((int.TryParse(textBox1.Text, out int num1))) && ((int.TryParse(textBox2.Text, out int num2)))) 
            {
                int sum = num1 + num2;
                textBox3.Text = sum.ToString();
            }
            else
            {
                MessageBox.Show("Vui long nhap so nguyen",  "Khong phai so nguyen" , MessageBoxButtons.OK , MessageBoxIcon.Warning);
            }

        }
    }
}
