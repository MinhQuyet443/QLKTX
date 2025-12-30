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
    public partial class Formquanlisinhvien : Form
    {
        public Formquanlisinhvien()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-6ET0A8B;Initial Catalog=QLKTX;Integrated Security=True");
        private void sinhvien()
        {
            if (con.State == ConnectionState.Closed)
            { con.Open(); }
            SqlCommand cmd = new SqlCommand("select *from sinhvien",con);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmd.Dispose();
            con.Close();
            dgv_sinhvien.DataSource = dt;
            dgv_sinhvien.Refresh();
        }
        private bool trungmasv(string masv)
        {
            if (con.State == ConnectionState.Closed)
            { con.Open(); }
            string sql = "Select count(*) from sinhvien where masv = '" + masv + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            int kq = (int)cmd.ExecuteScalar();
            if (kq > 0) return true;
            else return false;

        }


        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void bt_them_Click(object sender, EventArgs e)
        {
            string masv = txt_masv.Text.Trim();
            string tensv = txt_tensv.Text.Trim();
            string ngaysinh = dt_ngaysinh.Text.Trim();
            string lop = txt_lop.Text.Trim();
            string phong= txt_phong.Text.Trim();
            string quequan = txt_quequan.Text.Trim();
            string sodienthoai = txt_sodienthoai.Text.Trim();
            string email = txt_email.Text.Trim();
            if (!email.Contains("@"))
            {
                txt_email.Focus();
                MessageBox.Show("Email phải chưá @");
                return;
            }
            if (trungmasv(masv))
            {
                txt_masv.Focus();
                MessageBox.Show("Mã sinh viên đã tồn tại");
                return;
            }
            if (masv == "")
            {
                txt_masv.Focus();
                MessageBox.Show("Vui long nhap ma sinh vien!");
                return;
            }
            if (tensv == "")
            {
                txt_tensv.Focus();
                MessageBox.Show("Vui long nhap ten sinh vien!");
                return;
            }
            if (con.State == ConnectionState.Closed)
                con.Open();
            string sql = "Insert into sinhvien values(@masv,@tensv,@ngaysinh,@lop,@phong,@quequan,@sodienthoai,@email)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@masv", SqlDbType.VarChar, 50).Value = masv;
            cmd.Parameters.Add("@tensv", SqlDbType.NVarChar, 100).Value = tensv;
            cmd.Parameters.Add("@ngaysinh", SqlDbType.DateTime2).Value = dt_ngaysinh.Value;
            cmd.Parameters.Add("@lop", SqlDbType.VarChar, 50).Value = lop;
            cmd.Parameters.Add("@phong", SqlDbType.VarChar, 100).Value = phong;
            cmd.Parameters.Add("@quequan", SqlDbType.NVarChar, 50).Value = quequan;
            cmd.Parameters.Add("@sodienthoai", SqlDbType.VarChar, 50).Value = sodienthoai;
            cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
            cmd.ExecuteNonQuery();
            MessageBox.Show("Thêm thành công");
            sinhvien();
           
        }
        private void dgv_sinhvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            txt_masv.Text = dgv_sinhvien.Rows[i].Cells[0].Value.ToString();
            txt_tensv.Text = dgv_sinhvien.Rows[i].Cells[1].Value.ToString();
            dt_ngaysinh.Value = Convert.ToDateTime(dgv_sinhvien.Rows[i].Cells[2].Value);
            txt_lop.Text = dgv_sinhvien.Rows[i].Cells[3].Value.ToString();
            txt_phong.Text = dgv_sinhvien.Rows[i].Cells[4].Value.ToString();
            txt_quequan.Text = dgv_sinhvien.Rows[i].Cells[5].Value.ToString();
            txt_sodienthoai.Text = dgv_sinhvien.Rows[i].Cells[6].Value.ToString();
            txt_email.Text = dgv_sinhvien.Rows[i].Cells[7].Value.ToString();
            txt_masv.Enabled = false;
        }

        private void bt_sua_Click(object sender, EventArgs e)
        {
            string masv = txt_masv.Text.Trim();
            string tensv = txt_tensv.Text.Trim();
            DateTime  ngaysinh = dt_ngaysinh.Value;
            string lop = txt_lop.Text.Trim();
            string phong = txt_phong.Text.Trim();
            string quequan = txt_quequan.Text.Trim();
            string sodienthoai = txt_sodienthoai.Text.Trim();
            string email = txt_email.Text.Trim();
            if (con.State == ConnectionState.Closed)
                con.Open();
            string sql = "update sinhvien set tensv=@tensv,ngaysinh=@ngaysinh,lop=@lop,phong=@phong,quequan=@quequan,sodienthoai=@sodienthoai,email=@email where masv=@masv";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@masv", SqlDbType.NVarChar, 50).Value = masv;
            cmd.Parameters.Add("@tensv", SqlDbType.NVarChar, 100).Value = tensv;
            cmd.Parameters.Add("@ngaysinh", SqlDbType.DateTime2).Value = ngaysinh;
            cmd.Parameters.Add("@lop", SqlDbType.NVarChar, 50).Value = lop;
            cmd.Parameters.Add("@phong", SqlDbType.NVarChar, 100).Value = phong;
            cmd.Parameters.Add("@quequan", SqlDbType.NVarChar, 50).Value = quequan;
            cmd.Parameters.Add("@sodienthoai", SqlDbType.NVarChar, 50).Value = sodienthoai;
            cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = email;
            cmd.ExecuteNonQuery();
            
            con.Close();
            MessageBox.Show("Sửa thành công");
            sinhvien();

        }

        private void Formquanlisinhvien_Load(object sender, EventArgs e)
        {
            sinhvien();
        }

        private void bt_xoa_Click(object sender, EventArgs e)
        {
            string masv = txt_masv.Text.Trim();
            DialogResult kq = MessageBox.Show("Bạn chắc chắn muốn xóa", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.No) return;
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            string sql = "delete from sinhvien where masv = '" + masv + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            con.Close();
            sinhvien();
        }

        private void bt_thoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn chắc chắn muốn thoát", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
    }

