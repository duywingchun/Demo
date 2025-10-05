using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab01
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int A = int.Parse(textBox1.Text);
                int B = int.Parse(textBox2.Text);

                if (A > B)
                {
                    MessageBox.Show("A phải nhỏ hơn hoặc bằng B!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                textBox3.Clear();

                textBox3.AppendText($"BẢNG CỬU CHƯƠNG TỪ {A} ĐẾN {B}\r\n");
                textBox3.AppendText("---------------------------------\r\n");

                for (int i = A; i <= B; i++)
                {
                    textBox3.AppendText($"--- Bảng cửu chương {i} ---\r\n");
                    for (int j = 1; j <= 10; j++)
                    {
                        textBox3.AppendText($"{i} x {j} = {i * j}\r\n");
                    }
                    textBox3.AppendText("\r\n");
                }

                int hieu = A - B;
                BigInteger gt = GiaiThua(Math.Abs(hieu));
                textBox3.AppendText($"({A} - {B})! = {gt}\r\n");

                BigInteger tong = TinhTong(A, B);
                textBox3.AppendText($"Tổng S = A¹ + A² + ... + Aᴮ = {tong}\r\n");
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đúng 2 số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private BigInteger GiaiThua(int n)
        {
            BigInteger kq = 1;
            for (int i = 1; i <= n; i++)
                kq *= i;
            return kq;
        }
        private BigInteger TinhTong(int A, int B)
        {
            BigInteger tong = 0;
            for (int i = 1; i <= B; i++)
                tong += BigInteger.Pow(A, i);
            return tong;
        }
    }
}
