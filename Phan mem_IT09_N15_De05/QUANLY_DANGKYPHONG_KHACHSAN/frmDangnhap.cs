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
    public partial class frmDangnhap : Form
    {
        public frmDangnhap()
        {
            InitializeComponent();
        }
       
        Global_Function gf = new Global_Function();

        private void frmDangnhap_Load(object sender, EventArgs e)
        {
            // Gọi hàm đếm số dòng trong bảng nhân viên
            int count = gf.DemSoDong("tblNhanvien");

            txtUserID.Text = "032548956"; // Mặc định UserID để test
            txtPass.Text = "032548956";
            // Nếu chưa có nhân viên nào -> hiện nút đăng ký
            btnDangki.Visible = (count == 0);
        }
        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            if (gf.KiemtraDL_Tontai("tblNhanvien", "CCCD",txtUserID.Text) == false)
            {
                MessageBox.Show("Không có nhân viên !", "Thông báo");
                txtUserID.Focus();
                return;
            }
            bool ss = (txtPass.Text == txtUserID.Text);
            if (ss == false)
            {
                MessageBox.Show("Mật khẩu không đúng!", "Thông báo");
                txtPass.Focus();
                return;
            }
            Global_Function.Instance.Username = txtUserID.Text;

            this.Hide();

            frmBack frm = new frmBack();
            frm.FormClosed += (s, args) => this.Close(); // Đóng frmDangnhap khi frmBack đón
            frm.Show();
        }

        private void btnDangki_Click(object sender, EventArgs e)
        {
            // Mở form nhập nhân viên đầu tiên
            frmKhoitao f = new frmKhoitao();
            f.ShowDialog();

            // Sau khi thêm xong, ẩn nút đăng ký để tránh nhập thêm lần nữa
            btnDangki.Visible = false;

        }

        
    }
}
