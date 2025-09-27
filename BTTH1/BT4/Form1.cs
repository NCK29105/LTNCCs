using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Hàm kiểm tra dữ liệu nhập có phải số không
        private bool KiemTraSo(out double so1, out double so2)
        {
            bool kt1 = double.TryParse(textBox1.Text.Trim(), out so1);
            bool kt2 = double.TryParse(textBox2.Text.Trim(), out so2);

            if (!kt1 || !kt2)
            {
                MessageBox.Show("Vui lòng nhập đúng số!", "Lỗi nhập liệu",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                textBox3.Clear();
                return false;
            }
            return true;
        }

        // Cộng
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                if (KiemTraSo(out double so1, out double so2))
                    textBox3.Text = (so1 + so2).ToString();
            }
        }

        // Trừ
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                if (KiemTraSo(out double so1, out double so2))
                    textBox3.Text = (so1 - so2).ToString();
            }
        }

        // Nhân
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                if (KiemTraSo(out double so1, out double so2))
                    textBox3.Text = (so1 * so2).ToString();
            }
        }

        // Chia
        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                if (KiemTraSo(out double so1, out double so2))
                {
                    if (so2 == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Lỗi tính toán",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox3.Clear();
                    }
                    else
                    {
                        textBox3.Text = (so1 / so2).ToString();
                    }
                }
            }
        }
    }
}

