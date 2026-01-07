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

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmHoadon : Form
    {
        public frmHoadon()
        {
            InitializeComponent();
        }

        Global_Function gf = new Global_Function();
        string strSQL = "vwHoadon";

        private void button4_Click(object sender, EventArgs e)
        {
            string MaHD = txtMaHD.Text.ToString();

            if(MaHD.Trim().Length == 0 ) {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem chi tiết!", "Thông báo");
                return; }
            frmChitietHD frmChitietHD = new frmChitietHD(MaHD,txtTongHD.Text.ToString(),startDate.Value,endDate.Value);
            frmChitietHD.Show();
        }

        private void frmHoadon_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrHoadon);

            cbLoaiphong.Items.Add("Phòng đơn");
            cbLoaiphong.Items.Add("Phòng đôi");
            cbLoaiphong.SelectedIndex = 0;

            gf.HienthiDulieutrenComboBox("vwPhong_trong_don", "MaPhong", "MaPhong", cbMaphong);

            gf.HienthiDulieutrenComboBox("tblNhanvien", "MaNV", "HoTen", cbNhanvien);
            cbNhanvien.SelectedIndex = 0;


            cbThanhtoan.Items.Add("Chưa thanh toán");
            cbThanhtoan.Items.Add("Đã thanh toán");
            cbThanhtoan.SelectedIndex = 0;

            cbDK_timkiem.Items.Add(label2.Text);
            cbDK_timkiem.Items.Add(label3.Text);
            cbDK_timkiem.Items.Add(label4.Text);
            cbDK_timkiem.Items.Add(label6.Text);
            cbDK_timkiem.Items.Add(label7.Text);
            cbDK_timkiem.Items.Add(label8.Text);
            cbDK_timkiem.Items.Add(label5.Text);
            cbDK_timkiem.Items.Add(label9.Text);
            cbDK_timkiem.SelectedIndex = 0;
        }

        private void cbLoaiphong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoaiphong.SelectedIndex == 0)
            {
                gf.HienthiDulieutrenComboBox("vwPhong_trong_don", "MaPhong", "MaPhong", cbMaphong);
                return;
            }
            else
            {
                gf.HienthiDulieutrenComboBox("vwPhong_trong_doi", "MaPhong", "MaPhong", cbMaphong);
                return;
            }
        }

        private void dgrHoadon_Click(object sender, EventArgs e)
        {
            if (dgrHoadon.Rows.Count <= 0)
                return;
            txtMaHD.Text = dgrHoadon.CurrentRow.Cells[0].Value.ToString();
            cbLoaiphong.Text = dgrHoadon.CurrentRow.Cells[1].Value.ToString();
            cbMaphong.Text = dgrHoadon.CurrentRow.Cells[2].Value.ToString();
            startDate.Text = dgrHoadon.CurrentRow.Cells[3].Value.ToString();
            endDate.Text = dgrHoadon.CurrentRow.Cells[4].Value.ToString();
            txtGia.Text = dgrHoadon.CurrentRow.Cells[5].Value.ToString();
            txtCCCD.Text = dgrHoadon.CurrentRow.Cells[6].Value.ToString();
            txtTen.Text = dgrHoadon.CurrentRow.Cells[7].Value.ToString();
            txtSDT.Text = dgrHoadon.CurrentRow.Cells[8].Value.ToString();
            cbNhanvien.Text = dgrHoadon.CurrentRow.Cells[9].Value.ToString();
            cbThanhtoan.Text = dgrHoadon.CurrentRow.Cells[10].Value.ToString();
            txtTongHD.Text = dgrHoadon.CurrentRow.Cells[11].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtCCCD.Text.Trim().Length == 0 || txtTen.Text.Trim().Length == 0||txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa nhập đủ CCCD/Họ tên/SĐT của khách hàng!", "Thông báo");
                return;
            }
            if(gf.KiemtrDL_Trunglap("tblHoaDon", "MaHD", txtMaHD.Text) == true)
            {
                MessageBox.Show("Mã hóa đơn đã tồn tại", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Hoadon_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Maphong", int.Parse(cbMaphong.Text));
                cmd.Parameters.AddWithValue("@Ngaynhan", startDate.Value.Date);
                cmd.Parameters.AddWithValue("@Ngaytra", endDate.Value.Date);
                cmd.Parameters.AddWithValue("@Username", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@MaNV", int.Parse(cbNhanvien.SelectedValue.ToString()));
                cmd.Parameters.AddWithValue("@TrangThai", cbThanhtoan.Text);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text);

                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrHoadon);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Tạo hóa đơn thành công", "Thông báo");
            txtMaHD.Clear();
            cbLoaiphong.SelectedIndex = 0;
            txtGia.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            cbNhanvien.SelectedIndex = 0;
            cbThanhtoan.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!", "Thông báo");
                return;
            }
            if (txtCCCD.Text.Trim().Length == 0 || txtTen.Text.Trim().Length == 0 || txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa nhập đủ CCCD/Họ tên/SĐT của khách hàng!", "Thông báo");
                return;
            }
            
            try
            {
                if(gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Hoadon_update", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHD", int.Parse(txtMaHD.Text));
                cmd.Parameters.AddWithValue("@Maphong", int.Parse(cbMaphong.Text));
                cmd.Parameters.AddWithValue("@Ngaynhan", startDate.Value.Date);
                cmd.Parameters.AddWithValue("@Ngaytra", endDate.Value.Date);
                cmd.Parameters.AddWithValue("@Username", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@MaNV", int.Parse(cbNhanvien.SelectedValue.ToString()));
                cmd.Parameters.AddWithValue("@TrangThai", cbThanhtoan.Text);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text);

                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrHoadon);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }

            MessageBox.Show("Sửa hóa đơn thành công", "Thông báo");
            txtMaHD.Clear();
            cbLoaiphong.SelectedIndex = 0;
            txtGia.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            cbNhanvien.SelectedIndex = 0;
            cbThanhtoan.SelectedIndex = 0;

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Hoadon_delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHD", int.Parse(txtMaHD.Text));
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrHoadon);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }

            MessageBox.Show("Xóa hóa đơn thành công", "Thông báo");
            txtMaHD.Clear();
            cbLoaiphong.SelectedIndex = 0;
            txtGia.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            cbNhanvien.SelectedIndex = 0;
            cbThanhtoan.SelectedIndex = 0;
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string s = strSQL;
            if (cbDK_timkiem.SelectedIndex == 0)
            {
                s = s + " where [Mã hóa đơn] =" + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbDK_timkiem.SelectedIndex == 1)
            {
                s = s + " where [Loại phòng] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbDK_timkiem.SelectedIndex == 2)
            {
                s = s + " where [Mã phòng] = " + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbDK_timkiem.SelectedIndex == 3)
            {
                s = s + " where [CCCD] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 4)
            {
                s = s + " where [Họ tên] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 5)
            {
                s = s + " where [SĐT] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 6)
            {
                s = s + " where [Nhân viên tạo] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 7)
            {
                s = s + " where [Trạng thái thanh toán] = N'" + txtNhaptimkiem.Text + "'";
            }
            gf.HienthiDLtrenDTGV(s, dgrHoadon);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrHoadon);
            txtMaHD.Clear();
            cbLoaiphong.SelectedIndex = 0;
            txtGia.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            cbNhanvien.SelectedIndex = 0;
            cbThanhtoan.SelectedIndex = 0;
        }
    }
}
