using QLKTX;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKTX
{
    public partial class Formtrangchu : Form
    {
        public Formtrangchu()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void Formtrangchu_Click(object sender, EventArgs e)
        {


        }

        private void bt_quanlisinhvien_Click(object sender, EventArgs e)
        {
            Formquanlisinhvien f = new Formquanlisinhvien();

            f.Show();

            this.Hide();
        }


        private void pic_taikhoan_Click(object sender, EventArgs e)
        {
            grb_user.Visible = !grb_user.Visible;
        }

        private void bt_dx_Click(object sender, EventArgs e)
        {

            FormDN f = new FormDN();

            f.Show();

            this.Hide();
        }

        private void bt_quanlithongtin_Click(object sender, EventArgs e)
        {
            Formthongtincanhan f = new Formthongtincanhan();

            f.Show();

            this.Hide();
        }

        private void bt_quanliphong_Click(object sender, EventArgs e)
        {

            Formquanliphong f = new Formquanliphong();

            f.Show();

            this.Hide();

        }
    }
}

