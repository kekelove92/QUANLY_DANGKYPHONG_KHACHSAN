using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmBack : Form
    {
        public frmBack()
        {
            InitializeComponent();
        }

        private void frmBack_Load(object sender, EventArgs e)
        {
            frmTrangchu frm = new frmTrangchu();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuTrangchu_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmTrangchu frm = new frmTrangchu();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuDP_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmDatphong frm = new frmDatphong();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuDSKH_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmKhachhang frm = new frmKhachhang();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuQLHD_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmHoadon frm = new frmHoadon();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuPhong_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmPhong frm = new frmPhong();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuDV_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmDichvu frm = new frmDichvu();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void menuQLNS_Click(object sender, EventArgs e)
        {
            pnBack.Controls.Clear();
            frmNhansu frm = new frmNhansu();
            frm.TopLevel = false; // Không để form là top-level
            frm.FormBorderStyle = FormBorderStyle.None; // Loại bỏ viền
            frm.Dock = DockStyle.Fill;
            pnBack.Controls.Add(frm);
            frm.Show();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Thoát toàn bộ app
        }
    }
}
