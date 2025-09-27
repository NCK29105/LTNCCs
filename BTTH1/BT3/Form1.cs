using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox1.Focus();   // Khi mở form, con trỏ ở TextBox
        }

        // Nút Cập nhật
        private void button1_Click(object sender, EventArgs e)
        {
            int so;
            if (int.TryParse(textBox1.Text, out so) && so > 0)
            {
                comboBox1.Items.Add(so);
                textBox1.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập một số nguyên dương hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.SelectAll();
                textBox1.Focus();
            }
        }

        // Khi chọn 1 số trong ComboBox -> liệt kê ước số
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (comboBox1.SelectedItem != null)
            {
                int so = int.Parse(comboBox1.SelectedItem.ToString());
                for (int i = 1; i <= so; i++)
                {
                    if (so % i == 0)
                    {
                        listBox1.Items.Add(i);
                    }
                }
            }
        }

        // Tổng các ước số
        private void button2_Click(object sender, EventArgs e)
        {
            int tong = 0;
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                tong += int.Parse(listBox1.Items[i].ToString());
            }
            MessageBox.Show("Tổng các ước số = " + tong, "Kết quả");
        }

        // Đếm số lượng ước số chẵn
        private void button3_Click(object sender, EventArgs e)
        {
            int dem = 0;
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                int uoc = int.Parse(listBox1.Items[i].ToString());
                if (uoc % 2 == 0) dem++;
            }
            MessageBox.Show("Số lượng ước số chẵn = " + dem, "Kết quả");
        }

        // Đếm số lượng ước số nguyên tố
        private void button4_Click(object sender, EventArgs e)
        {
            int dem = 0;
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                int uoc = int.Parse(listBox1.Items[i].ToString());
                if (LaNguyenTo(uoc)) dem++;
            }
            MessageBox.Show("Số lượng ước số nguyên tố = " + dem, "Kết quả");
        }

        // Hàm kiểm tra số nguyên tố
        private bool LaNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        // Nút Thoát
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


