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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }


        static string[] donVi = { " ", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        static string DocHangChuc(int so, bool coHangTram)
        {
            string result = "";
            int chuc = so / 10;
            int donvi = so % 10;
            if (chuc > 1)
            {
                result = donVi[chuc] + " mươi";
                if (donvi == 1) result += "mốt";
                else if (donvi == 5) result += "lăm";
                else if (donvi > 0) result += " " + donVi[donvi];
            }
            else if (chuc == 1)
            {
                result = "mười";
                if (donvi == 5) result += "lăm";
                else if (donvi > 0) result += " " + donVi[donvi];
            }
            else if (coHangTram && donvi > 0)
            {
                result = "lẻ" + donVi[donvi];
            }
            else if (donvi > 0)
            {
                result = donVi[donvi];
            }
            return result;
        }
        static string DocBaSo(int so)
        {
            string result = " ";
            int tram = so / 100;
            int chucdonvi = so % 100;

            if (tram > 0)
            {
                result = donVi[tram] + " trăm";
                if (chucdonvi > 0) result += " " + DocHangChuc(chucdonvi, true);
            }
            else
            {
                if (chucdonvi > 0) result = DocHangChuc(chucdonvi, false);
            }
            return result;
        }
        static string DocSo(int so)
        {
            if (so == 0) return "không";
            string result = "";
            string[] hang = { " ", "nghìn", "triệu", "tỷ" };
            int i = 0;
            while (so > 0)
            {
                int baSo = so % 1000;
                if (baSo > 0)
                {
                    string chu = DocBaSo(baSo);
                    result = chu + " " + hang[i] + (result == " " ? " " : " " + result);
                }
                so /= 1000;
                i++;
            }
            return result.Trim();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int num))
            {
                string chu = DocSo(num);
                textBox2.Text = chu;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
