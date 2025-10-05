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
    public partial class Form6 : Form
    {
        Dictionary<string, (int giaChuan, List<int> phongChieu)> movies = new Dictionary<string, (int, List<int>)>()
        {
            { "Đào, phở và piano", (45000, new List<int>{1,2,3}) },
            { "Mai", (100000, new List<int>{2,3}) },
            { "Gặp lại chị bầu", (70000, new List<int>{1}) },
            { "Tarot", (90000, new List<int>{3}) }
        };
        Dictionary<string, string> seatTypes = new Dictionary<string, string>()
{
        { "A1", "Vot" }, { "A5", "Vot" }, { "C1", "Vot" }, { "C5", "Vot" },
        { "A2", "Thuong" }, { "A3", "Thuong" }, { "A4", "Thuong" },
        { "C2", "Thuong" }, { "C3", "Thuong" }, { "C4", "Thuong" },
        { "B2", "VIP" }, { "B3", "VIP" }, { "B4", "VIP" }
};
        public Form6()
        {
            InitializeComponent();
        }
        private void Form6_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(movies.Keys.ToArray());
            checkedListBox1.Items.AddRange(new object[]
{
            "A1", "A2", "A3", "A4", "A5",
            "B1", "B2", "B3", "B4", "B5",
            "C1", "C2", "C3", "C4", "C5"
});
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string movie = comboBox1.SelectedItem.ToString();
            comboBox2.Items.Clear();
            foreach (int room in movies[movie].phongChieu)
            {
                comboBox2.Items.Add(room);
            }
            if (comboBox2.Items.Count > 0)
                comboBox2.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string hoTen = textBox2.Text.Trim();
            string phim = comboBox1.SelectedItem?.ToString();
            string rap = comboBox2.SelectedItem?.ToString(); 

            var gheDaChon = checkedListBox1.CheckedItems.Cast<string>().ToList();

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (phim == null || rap == null)
            {
                MessageBox.Show("Vui lòng chọn phim và rạp!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (gheDaChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int giaChuan = movies[phim].giaChuan;
            int tongTien = 0;

            foreach (string seat in gheDaChon)
            {
                string type = seatTypes.ContainsKey(seat) ? seatTypes[seat] : "Thuong";

                if (type == "Vot") tongTien += giaChuan / 4;
                else if (type == "Thuong") tongTien += giaChuan;
                else if (type == "VIP") tongTien += giaChuan * 2;
            }

            textBox1.Text = tongTien.ToString("N0") + " VNĐ"; 

            string thongTin = $"Khách hàng: {hoTen}\n" +
                              $"Phim: {phim}\n" +
                              $"Rạp: {rap}\n" +
                              $"Ghế: {string.Join(", ", gheDaChon)}\n" +
                              $"Tổng tiền: {tongTien:N0} VNĐ";

            MessageBox.Show(thongTin, "Xác nhận thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate
            {
                TinhTongTien();
            });
        }
        private void TinhTongTien()
        {
            if (comboBox1.SelectedItem == null) return;

            string movie = comboBox1.SelectedItem.ToString();
            int giaChuan = movies[movie].giaChuan;
            int tongTien = 0;

            foreach (var item in checkedListBox1.CheckedItems)
            {
                string seat = item.ToString();
                string type = seatTypes.ContainsKey(seat) ? seatTypes[seat] : "Thuong";

                if (type == "Vot") tongTien += giaChuan / 4;
                else if (type == "Thuong") tongTien += giaChuan;
                else if (type == "VIP") tongTien += giaChuan * 2;
            }

            textBox1.Text = tongTien.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
