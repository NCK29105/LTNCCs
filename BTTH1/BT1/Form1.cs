using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BT1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Nút Đăng nhập
        private void button1_Click(object sender, EventArgs e)
        {
            string thongbao;
            thongbao = "Ten đang nhap la: ";
            thongbao += this.textBox1.Text;
            thongbao += "\n\rMat khau la: ";
            thongbao += this.textBox2.Text;

            if (this.checkBox1.Checked == true)
            {
                thongbao += "\n\rBan ci ghi nho khong.";
            }

            MessageBox.Show(thongbao, "Thong bao");
        }

        // Nút Xóa
        private void button2_Click(object sender, EventArgs e)
        {
            this.textBox1.Clear();
            this.textBox2.Clear();
            this.textBox1.Focus();
        }

        // Nút Dừng
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

