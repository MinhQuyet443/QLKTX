using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLKTX
{
    public partial class FormDN : Form
    {
        public FormDN()
        {
            InitializeComponent();
        }
        //kết nối database
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-6ET0A8B;Initial Catalog=QLKTX;Integrated Security=True");

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        // nút đăng nhập
        private void button1_Click(object sender, EventArgs e)
        {
            string sodienthoai = txt_sodienthoai.Text.Trim();

            string matkhau = txt_matkhau.Text.Trim();

            if (con.State == ConnectionState.Closed) con.Open();

            string sql = "select count (*)from dangnhap where sodienthoai=@sodienthoai and matkhau=@matkhau ";



            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("sodienthoai", sodienthoai);

            cmd.Parameters.AddWithValue("matkhau", matkhau);

            int kq = (int)cmd.ExecuteScalar();

            if (kq > 0)

            {
                Session.sodienthoai = txt_sodienthoai.Text;  // Lưu sdt người đang đăng nhập
                Formtrangchu f = new Formtrangchu();
                f.Show();
                this.Hide();
            }

            else

            {

                MessageBox.Show("Sai số điện thoại hoặc mật khẩu");

            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
