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
using System.Data.SqlClient;

namespace QLKTX
{
    public partial class Formquanliphong : Form
    {
        public Formquanliphong()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-6ET0A8B;Initial Catalog=QLKTX;Integrated Security=True");

        private void Formquanliphong_Load(object sender, EventArgs e)
        {

        }
        void LoadSinhVienTheoPhong(string phong)
        {
            if (con.State == ConnectionState.Closed) con.Open();

            string sql = "SELECT masv, tensv, ngaysinh, lop, phong, quequan, sodienthoai, email from sinhvien where phong = @phong";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@phong", phong);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgv_sinhvien.DataSource = dt;
        }

        private void bt_101_Click(object sender, EventArgs e)
        {
            LoadSinhVienTheoPhong("101");
        }
    }
}
