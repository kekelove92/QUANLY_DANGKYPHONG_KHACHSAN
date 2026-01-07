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
    public partial class frmKhachhang : Form
    {
        public frmKhachhang()
        {
            InitializeComponent();
        }

        Global_Function gf = new Global_Function();
        string strSQL = "vwKhachhang";
        private void frmKhachhang_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL,dgrKhachhang);

            cbGioitinh.Items.Add("Nam");
            cbGioitinh.Items.Add("Nữ");
            cbGioitinh.SelectedIndex = 0;

            cbTrangthaithue.Items.Add("Đặt phòng");
            cbTrangthaithue.Items.Add("Đã nhận phòng");
            cbTrangthaithue.Items.Add("Đã trả phòng");
            cbTrangthaithue.SelectedIndex = 0;

            cbDK_timkiem.Items.Add(label12.Text);
            cbDK_timkiem.Items.Add(label2.Text);
            cbDK_timkiem.Items.Add(label3.Text);
            cbDK_timkiem.Items.Add(label5.Text);
            cbDK_timkiem.Items.Add(label6.Text);
            cbDK_timkiem.Items.Add(label10.Text);
            cbDK_timkiem.Items.Add(label11.Text);
            cbDK_timkiem.SelectedIndex = 0;
        }

        private void dgrKhachhang_Click(object sender, EventArgs e)
        {
            if (dgrKhachhang.Rows.Count <= 0)
                return;
            txtMaKH.Text = dgrKhachhang.CurrentRow.Cells[0].Value.ToString();
            txtCCCD.Text = dgrKhachhang.CurrentRow.Cells[1].Value.ToString();
            txtTen.Text = dgrKhachhang.CurrentRow.Cells[2].Value.ToString();
            txtSDT.Text = dgrKhachhang.CurrentRow.Cells[3].Value.ToString();
            cbGioitinh.Text = dgrKhachhang.CurrentRow.Cells[4].Value.ToString();
            cbTrangthaithue.Text = dgrKhachhang.CurrentRow.Cells[5].Value.ToString();
            txtDiachi.Text = dgrKhachhang.CurrentRow.Cells[6].Value.ToString();
            txtSolanthue.Text = dgrKhachhang.CurrentRow.Cells[7].Value.ToString();
            txtSoDV.Text = dgrKhachhang.CurrentRow.Cells[8].Value.ToString();
            txtTongHD.Text = dgrKhachhang.CurrentRow.Cells[9].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            
            if (txtCCCD.Text.Trim().Length == 0 || txtTen.Text.Trim().Length == 0||txtSDT.Text.Trim().Length==0)
            {
                MessageBox.Show("Chưa nhập đủ Tên khách hàng/CCCD/SĐT!", "Thông báo");
                return;
            }


            if (gf.KiemtrDL_Trunglap(strSQL, "CCCD", txtCCCD.Text) == true)
            {
                MessageBox.Show("CCCD đã tồn tại!", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Khachhang_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Gioitinh", cbGioitinh.Text);
                cmd.Parameters.AddWithValue("@Trangthai", cbTrangthaithue.Text);
                cmd.Parameters.AddWithValue("@Diachi", txtDiachi.Text);
                cmd.Parameters.AddWithValue("@Created_by", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@Update_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrKhachhang);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo");
            txtMaKH.Clear();
            txtCCCD.Clear(); 
            txtTen.Clear();
            txtSDT.Clear();
            txtDiachi.Clear();
            txtSoDV.Clear();
            txtSolanthue.Clear();
            txtTongHD.Clear();
            cbGioitinh.SelectedIndex = 0;
            cbTrangthaithue.SelectedIndex = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa chọn khách hàng cần sửa!", "Thông báo");
                return;
            }
            if (txtCCCD.Text.Trim().Length == 0 || txtTen.Text.Trim().Length == 0 || txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa nhập đủ Tên nhân sự/CCCD/SĐT!", "Thông báo");
                return;
            }

            try 
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Khachhang_sua", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaKH", int.Parse(txtMaKH.Text));
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Gioitinh", cbGioitinh.Text);
                cmd.Parameters.AddWithValue("@Trangthai", cbTrangthaithue.Text);
                cmd.Parameters.AddWithValue("@Diachi", txtDiachi.Text);
                cmd.Parameters.AddWithValue("@Update_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrKhachhang);
                cmd.Dispose();
            } 
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Sửa khách hàng thành công!", "Thông báo");
            txtMaKH.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            txtDiachi.Clear();
            txtSoDV.Clear();
            txtSolanthue.Clear();
            txtTongHD.Clear();
            cbGioitinh.SelectedIndex = 0;
            cbTrangthaithue.SelectedIndex = 0;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa chọn khách hàng cần xóa!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Khachhang_delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaKH", int.Parse(txtMaKH.Text));
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrKhachhang);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Xóa khách hàng thành công!", "Thông báo");
            txtMaKH.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            txtDiachi.Clear();
            txtSoDV.Clear();
            txtSolanthue.Clear();
            txtTongHD.Clear();
            cbGioitinh.SelectedIndex = 0;
            cbTrangthaithue.SelectedIndex = 0;
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string s = strSQL;
            if (cbDK_timkiem.SelectedIndex == 0)
            {
                s = s + " where [Mã khách hàng] =" + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbDK_timkiem.SelectedIndex == 2)
            {
                s = s + " where [Họ và tên] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 1)
            {
                s = s + " where [CCCD] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 3)
            {
                s = s + " where [SĐT] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 4)
            {
                s = s + " where [Giới tính] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbDK_timkiem.SelectedIndex == 5)
            {
                s = s + " where [Trạng thái thuê] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbDK_timkiem.SelectedIndex == 6)
            {
                s = s + " where [Địa chỉ] like N'%" + txtNhaptimkiem.Text + "%'";
            }

            gf.HienthiDLtrenDTGV(s, dgrKhachhang);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrKhachhang);
            txtMaKH.Clear();
            txtCCCD.Clear();
            txtTen.Clear();
            txtSDT.Clear();
            txtDiachi.Clear();
            txtSoDV.Clear();
            txtSolanthue.Clear();
            txtTongHD.Clear();
            cbGioitinh.SelectedIndex = 0;
            cbTrangthaithue.SelectedIndex = 0;
            cbDK_timkiem.SelectedIndex = 0;
        }
    }
}
