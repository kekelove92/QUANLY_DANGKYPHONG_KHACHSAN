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
    public partial class frmPhong : Form
    {
        public frmPhong()
        {
            InitializeComponent();
        }
        Global_Function gf  = new Global_Function();
        string strSQL = "vwPhong";

        private void frmPhong_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrPhong);
            cbDK_timkiem.Items.Add(label3.Text);//Mã phòng
            cbDK_timkiem.Items.Add(label4.Text);//Loại phòng
            cbDK_timkiem.Items.Add(label5.Text);//Tầng
            cbDK_timkiem.Items.Add(label6.Text);//Tên phòng
            cbDK_timkiem.Items.Add(label7.Text);//Trạng thái phòng
            cbDK_timkiem.Items.Add(label8.Text);//Cơ sở vật chất
            cbDK_timkiem.SelectedIndex = 0;

            cbLoaiphong.Items.Add("Phòng đơn");
            cbLoaiphong.Items.Add("Phòng đôi");
            cbLoaiphong.SelectedIndex = 0;

            cbTang.Items.Add("1");
            cbTang.Items.Add("2");
            cbTang.Items.Add("3");
            cbTang.Items.Add("4");
            cbTang.Items.Add("5");
            cbTang.Items.Add("6");
            cbTang.Items.Add("7");
            cbTang.Items.Add("8");
            cbTang.SelectedIndex = 0;

            cbTrangthai.Items.Add("Đang trống");
            cbTrangthai.Items.Add("Đang thuê");
            cbTrangthai.Items.Add("Bảo trì");
            cbTrangthai.SelectedIndex = 0;

        }

        private void dgrPhong_Click(object sender, EventArgs e)
        {
            if (dgrPhong.Rows.Count <= 0)
                return;
            txtMaphong.Text = dgrPhong.CurrentRow.Cells[0].Value.ToString();
            txtTenphong.Text = dgrPhong.CurrentRow.Cells[1].Value.ToString();
            cbTang.Text = dgrPhong.CurrentRow.Cells[2].Value.ToString();
            cbLoaiphong.Text = dgrPhong.CurrentRow.Cells[3].Value.ToString();
            txtGiathue.Text = dgrPhong.CurrentRow.Cells[4].Value.ToString();
            cbTrangthai.Text = dgrPhong.CurrentRow.Cells[5].Value.ToString();
            if (dgrPhong.CurrentRow.Cells[6].Value.ToString() == rbTrungbinh.Text)
                rbTrungbinh.Checked = true;
            if (dgrPhong.CurrentRow.Cells[6].Value.ToString() == rbCaocap.Text)
                rbCaocap.Checked = true;
            if (dgrPhong.CurrentRow.Cells[6].Value.ToString() == rbTongthong.Text)
                rbTongthong.Checked = true;
            txtDoanhthu.Text = dgrPhong.CurrentRow.Cells[7].Value.ToString();
            txtSolan.Text = dgrPhong.CurrentRow.Cells[8].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            if (txtMaphong.Text.Trim().Length != 0)
            {

                if (gf.KiemtrDL_Trunglapint("tblPhong", "Maphong", int.Parse(txtMaphong.Text)) == true)
                {
                    MessageBox.Show("Mã phòng đã tồn tại. Vui lòng nhập mã phòng mới!", "Thông báo");
                    return;
                }
            }

            if (txtTenphong.Text.Trim().Length == 0 || txtGiathue.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng nhập Tên phòng/Giá thuê!", "Thong bao");
                return;
            }
            if (gf.KiemtraDL_Decimal(txtGiathue.Text) == false)
            {
                MessageBox.Show("Vui lòng nhập lại giá thuê!", "Thông báo");
                return;
            }
            if (rbCaocap.Checked == false && rbTongthong.Checked == false && rbTrungbinh.Checked == false)
            {
                MessageBox.Show("Vui lòng chọn Cơ sở vật chất!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Phong_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoaiPhong", cbLoaiphong.Text);
                cmd.Parameters.AddWithValue("@Tang", cbTang.Text);
                cmd.Parameters.AddWithValue("@Tenphong", txtTenphong.Text);
                cmd.Parameters.AddWithValue("@Dongia", txtGiathue.Text);
                cmd.Parameters.AddWithValue("@Trangthai", cbTrangthai.Text);
                cmd.Parameters.AddWithValue("@Created_by", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@Updated_by", Global_Function.Instance.Username);
                if(rbCaocap.Checked == true)
                    cmd.Parameters.AddWithValue("@CSVC", "Cao cấp");
                if (rbTongthong.Checked == true)
                    cmd.Parameters.AddWithValue("@CSVC", "Tổng thống");
                if (rbTrungbinh.Checked == true)
                    cmd.Parameters.AddWithValue("@CSVC", "Trung bình");
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrPhong);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message, "Thông báo");
                    return;
                }

            }
            MessageBox.Show("Thêm phòng thành công!", "Thông báo");
            txtDoanhthu.Clear();
            txtTenphong.Clear();
            txtSolan.Clear(); 
            txtMaphong.Clear();
            txtGiathue.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if(txtMaphong.Text.Trim().Length ==0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa!", "Thông báo");
                return ;
            }

            if (gf.KiemtrDL_Trunglapint("tblPhong", "Maphong", int.Parse(txtMaphong.Text)) == false)
            {
                MessageBox.Show("Mã phòng không tồn tại. Vui lòng chọn phòng cần sửa!", "Thông báo");
                return;
            }

            if (txtTenphong.Text.Trim().Length == 0 || txtGiathue.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng nhập Tên phòng/Giá thuê!", "Thong bao");
                return;
            }
            if (gf.KiemtraDL_Decimal(txtGiathue.Text) == false)
            {
                MessageBox.Show("Vui lòng nhập lại giá thuê!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Phong_update", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Maphong", int.Parse(txtMaphong.Text));
                cmd.Parameters.AddWithValue("@LoaiPhong", cbLoaiphong.Text);
                cmd.Parameters.AddWithValue("@Tang", cbTang.Text);
                cmd.Parameters.AddWithValue("@Tenphong", txtTenphong.Text);
                cmd.Parameters.AddWithValue("@Dongia", txtGiathue.Text);
                cmd.Parameters.AddWithValue("@Trangthai", cbTrangthai.Text);
                cmd.Parameters.AddWithValue("@Updated_by", Global_Function.Instance.Username);
                if (rbCaocap.Checked == true)
                    cmd.Parameters.AddWithValue("@CSVC", "Cao cấp");
                if (rbTongthong.Checked == true)
                    cmd.Parameters.AddWithValue("@CSVC", "Tổng thống");
                if (rbTrungbinh.Checked == true)
                    cmd.Parameters.AddWithValue("@CSVC", "Trung bình");

                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrPhong);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Sửa phòng thành công!", "Thông báo");
            txtDoanhthu.Clear();
            txtTenphong.Clear();
            txtSolan.Clear();
            txtMaphong.Clear();
            txtGiathue.Clear();

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if(txtMaphong.Text.Trim().Length==0)
            {
                MessageBox.Show("Vui lòng chọn mã phòng cần xóa!");
                return;
            }
            if (gf.KiemtrDL_Trunglapint("tblPhong", "Maphong", int.Parse(txtMaphong.Text)) == false)
            {
                MessageBox.Show("Mã phòng không tồn tại. Vui lòng chọn phòng cần xóa!", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Phong_Delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Maphong", int.Parse(txtMaphong.Text));
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrPhong);
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Đã xóa phòng thành công!", "Thông báo");
            txtDoanhthu.Clear();
            txtTenphong.Clear();
            txtSolan.Clear();
            txtMaphong.Clear();
            txtGiathue.Clear();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string s = strSQL;
            if (cbDK_timkiem.SelectedIndex == 0)
            {
                s = s + " where [Mã phòng] =" + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbDK_timkiem.SelectedIndex == 1)
            {
                s = s + " where [Loại phòng] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbDK_timkiem.SelectedIndex == 2)
            {
                s = s + " where [Tầng] = " + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbDK_timkiem.SelectedIndex == 3)
            {
                s = s + " where [Tên phòng] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 4)
            {
                s = s + " where [Trạng thái] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbDK_timkiem.SelectedIndex == 5)
            {
                s = s + " where [Cơ sở vật chất] = N'" + txtNhaptimkiem.Text + "'";
            }
            
            gf.HienthiDLtrenDTGV(s, dgrPhong);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrPhong);
            cbDK_timkiem.SelectedIndex = 0;
            txtNhaptimkiem.Clear();
            txtDoanhthu.Clear();
            txtTenphong.Clear();
            txtSolan.Clear();
            txtMaphong.Clear();
            txtGiathue.Clear();
        }
    }
}
