using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKTX
{
    public partial class Formthongtincanhan : Form
    {
        public Formthongtincanhan()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-6ET0A8B;Initial Catalog=QLKTX;Integrated Security=True");


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Formthongtincanhan_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6ET0A8B;Initial Catalog=QLKTX;Integrated Security=True"))
            {
                con.Open();

                string sql = "SELECT maquanli, hovaten, email, Sodienthoai FROM dangnhap WHERE sodienthoai=@sodienthoai";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@sodienthoai", Session.sodienthoai);
    

                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txt_maquanli.Text = rd["maquanli"].ToString();
                    txt_hovaten.Text = rd["hovaten"].ToString();
                    txt_email.Text = rd["email"].ToString();
                    txt_sodienthoai.Text = rd["sodienthoai"].ToString();
                }
            }

        }

        private void bt_luu_Click(object sender, EventArgs e)
        {
            string hovaten = txt_hovaten.Text.Trim();
            string email = txt_email.Text.Trim();
            string sodienthoai = txt_sodienthoai.Text.Trim();
            string maquanli = txt_maquanli.Text.Trim();

            if (con.State == ConnectionState.Closed)
                con.Open();

            string sql = "UPDATE dangnhap SET hovaten=@hovaten, sodienthoai=@sodienthoai, email=@email WHERE maquanli=@maquanli";
            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@hovaten", hovaten);
            cmd.Parameters.AddWithValue("@sodienthoai", sodienthoai);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@maquanli", maquanli);
            
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Sửa thành công");

        }
    }
}
