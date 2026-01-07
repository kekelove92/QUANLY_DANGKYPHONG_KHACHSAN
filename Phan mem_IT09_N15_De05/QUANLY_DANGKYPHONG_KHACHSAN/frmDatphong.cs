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
    public partial class frmDatphong : Form
    {
        public frmDatphong()
        {
            InitializeComponent();
        }

        Global_Function gf = new Global_Function();
        string strSQL = "vwDangky";

        private void frmDatphong_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrDangky);
            cbLoaiphong.Items.Add("Phòng đơn");
            cbLoaiphong.Items.Add("Phòng đôi");
            cbLoaiphong.SelectedIndex = 0;

            gf.HienthiDulieutrenComboBox("vwPhong_trong_don", "MaPhong", "MaPhong", cbMaphong);


            cbTrangthaidat.Items.Add("Đặt phòng");
            cbTrangthaidat.Items.Add("Ðã nhận phòng");
            cbTrangthaidat.Items.Add("Đã trả phòng");
            cbTrangthaidat.SelectedIndex = 0;

            cbDK_timkiem.Items.Add(label3.Text);
            cbDK_timkiem.Items.Add(label4.Text);
            cbDK_timkiem.Items.Add(label8.Text);
            cbDK_timkiem.Items.Add(label9.Text);
            cbDK_timkiem.Items.Add(label10.Text);
            cbDK_timkiem.Items.Add(label13.Text);
            cbDK_timkiem.SelectedIndex = 0;
            txtDongia.Text = "";
        }

        private void dgrDangky_Click(object sender, EventArgs e)
        {
            if (dgrDangky.Rows.Count <= 0)
                return;
            txtMadk.Text = dgrDangky.CurrentRow.Cells[0].Value.ToString();
            txtHoten.Text = dgrDangky.CurrentRow.Cells[1].Value.ToString();
            cbMaphong.Text = dgrDangky.CurrentRow.Cells[2].Value.ToString();
            //cbLoaiphong.Text = drgNhansu.CurrentRow.Cells[3].Value.ToString();
            cbLoaiphong.Text = dgrDangky.CurrentRow.Cells[4].Value.ToString();
            txtCCCD.Text = dgrDangky.CurrentRow.Cells[5].Value.ToString();
            txtSDT.Text = dgrDangky.CurrentRow.Cells[6].Value.ToString();
            txtDongia.Text = dgrDangky.CurrentRow.Cells[7].Value.ToString();
            startDate.Text = dgrDangky.CurrentRow.Cells[8].Value.ToString();
            endDate.Text = dgrDangky.CurrentRow.Cells[9].Value.ToString();
            cbTrangthaidat.Text = dgrDangky.CurrentRow.Cells[10].Value.ToString();
        }

        private void btnDatphong_Click(object sender, EventArgs e)
        {
            if (txtCCCD.Text.Trim().Length == 0 || txtHoten.Text.Trim().Length == 0 || txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa nhập đủ Tên khách hàng/CCCD/SĐT của khách hàng!", "Thông báo");
                return;
            }  

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Dangky_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Maphong", cbMaphong.Text);
                cmd.Parameters.AddWithValue("@Ngaynhan", startDate.Value.Date);
                cmd.Parameters.AddWithValue("@Ngaytra", endDate.Value.Date);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@Hoten", txtHoten.Text);
                cmd.Parameters.AddWithValue("@Trangthaidat", cbTrangthaidat.Text);
                cmd.Parameters.AddWithValue("@Username", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrDangky);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }

            MessageBox.Show("Thêm đăng ký đặt phòng thành công!", "Thông báo");
            txtCCCD.Clear();
            txtHoten.Clear();
            txtMadk.Clear();
            txtThanhtien.Clear();
            cbTrangthaidat.SelectedIndex = 0;
            cbLoaiphong.SelectedIndex = 0;
            txtSDT.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMadk.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn đăng ký cần sửa!", "Thông báo");
                return;
            }
            if (txtCCCD.Text.Trim().Length == 0 || txtHoten.Text.Trim().Length == 0 || txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa nhập đủ Tên khách hàng/CCCD/SĐT của khách hàng!", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Dangky_update", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDangKy", txtMadk.Text);
                cmd.Parameters.AddWithValue("@Maphong", cbMaphong.Text);
                cmd.Parameters.AddWithValue("@Ngaynhan", startDate.Value.Date);
                cmd.Parameters.AddWithValue("@Ngaytra", endDate.Value.Date);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@Hoten", txtHoten.Text);
                cmd.Parameters.AddWithValue("@Trangthaidat", cbTrangthaidat.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrDangky);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }

            MessageBox.Show("Sửa đăng ký đặt phòng thành công!", "Thông báo");
            txtCCCD.Clear();
            txtHoten.Clear();
            txtMadk.Clear();
            txtThanhtien.Clear();
            cbTrangthaidat.SelectedIndex = 0;
            cbLoaiphong.SelectedIndex = 0;
            txtSDT.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMadk.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn đăng ký cần xóa!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Dangky_delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDangky", int.Parse(txtMadk.Text));
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrDangky);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Xóa đăng ký đặt phòng thành công!", "Thông báo");
            txtCCCD.Clear();
            txtHoten.Clear();
            txtMadk.Clear();
            txtThanhtien.Clear();
            cbTrangthaidat.SelectedIndex = 0;
            cbLoaiphong.SelectedIndex = 0;
            txtSDT.Clear();
        }


        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string s = strSQL;
            if (cbDK_timkiem.SelectedIndex == 0)
            {
                s = s + " where [Loại phòng] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbDK_timkiem.SelectedIndex == 1)
            {
                s = s + " where [Mã phòng] =" + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbDK_timkiem.SelectedIndex == 2)
            {
                s = s + " where [CCCD] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 3)
            {
                s = s + " where [Họ tên khách hàng] like N'%" + txtNhaptimkiem.Text + "%'";
            }
            if (cbDK_timkiem.SelectedIndex == 4)
            {
                s = s + " where [SĐT] like N'%" + txtNhaptimkiem.Text + "%'";
            }

            gf.HienthiDLtrenDTGV(s, dgrDangky);
        }
        private void btnReload_Click(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrDangky);
            txtCCCD.Clear();
            txtHoten.Clear();
            txtMadk.Clear();
            txtThanhtien.Clear();
            cbTrangthaidat.SelectedIndex = 0;
            cbLoaiphong.SelectedIndex = 0;
            txtSDT.Clear();
        }

        private void cbLoaiphong_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbLoaiphong.SelectedIndex == 0)
            {
                gf.HienthiDulieutrenComboBox("vwPhong_trong_don", "MaPhong", "MaPhong", cbMaphong);
            }
            else
            {
                gf.HienthiDulieutrenComboBox("vwPhong_trong_doi", "MaPhong", "MaPhong", cbMaphong);
            }

        }

        private void cbMaphong_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!gf.KetnoiCSDL())
                    return;

                // Nếu SelectedValue null thì thoát
                if (cbMaphong.SelectedValue == null)
                {
                    txtDongia.Text = "";
                    return;
                }

                // Convert SelectedValue sang int
                if (int.TryParse(cbMaphong.SelectedValue.ToString(), out int maPhong))
                {
                    SqlCommand cmd = new SqlCommand("SELECT Dongia FROM tblPhong WHERE MaPhong = @MaPhong", gf.cnn);
                    cmd.Parameters.AddWithValue("@MaPhong", maPhong);

                    object result = cmd.ExecuteScalar();
                    txtDongia.Text = (result != null) ? result.ToString() : "";
                    cmd.Dispose();
                }
                else
                {
                    txtDongia.Text = "";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Thông báo");
            }
        }


        private void btnTaohoadon_Click(object sender, EventArgs e)
        {
            if (txtMadk.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn đăng ký cần tạo hóa đơn!", "Thông báo");
                return;
            }
            string MaNV="";

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                string query = "Select MaNV from tblNhanvien where CCCD = '" + Global_Function.Instance.Username + "'";
                SqlCommand cmd = new SqlCommand(query, gf.cnn);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    MaNV = Convert.ToString(result);
                }
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Hoadon_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Maphong", int.Parse(dgrDangky.CurrentRow.Cells[2].Value.ToString()));
                cmd.Parameters.AddWithValue("@Ngaynhan", startDate.Value.Date);
                cmd.Parameters.AddWithValue("@Ngaytra", endDate.Value.Date);
                cmd.Parameters.AddWithValue("@Username", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@MaNV", MaNV);
                cmd.Parameters.AddWithValue("@TrangThai", "Chưa thanh toán");
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@Ten", txtHoten.Text);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo");
            txtCCCD.Clear();
            txtHoten.Clear();
            txtMadk.Clear();
            txtThanhtien.Clear();
            cbTrangthaidat.SelectedIndex = 0;
            cbLoaiphong.SelectedIndex = 0;
            txtSDT.Clear();
        }

        private void btnTraphong_Click(object sender, EventArgs e)
        {
            if (txtMadk.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn đăng ký cần trả phòng!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Traphong", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDK", int.Parse(txtMadk.Text));
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Trả phòng thành công!", "Thông báo");
            gf.HienthiDLtrenDTGV(strSQL, dgrDangky);
            txtCCCD.Clear();
            txtHoten.Clear();
            txtMadk.Clear();
            txtThanhtien.Clear();
            cbTrangthaidat.SelectedIndex = 0;
            cbLoaiphong.SelectedIndex = 0;
            txtSDT.Clear();
        }

        private void txtDongia_TextChanged(object sender, EventArgs e)
        {

            if (txtDongia.Text.Trim().Length > 0 && startDate.Value.Date == endDate.Value.Date)
            {
                txtThanhtien.Text = txtDongia.Text;
            }


            if (txtDongia.Text.Trim().Length > 0 && startDate.Value.Date != endDate.Value.Date)
            {
                TimeSpan khoangThoiGian = endDate.Value.Date - startDate.Value.Date;

                decimal a = decimal.Parse(txtDongia.Text.ToString());
                int b = khoangThoiGian.Days +1;
                decimal c = a * b;
                txtThanhtien.Text = c.ToString();
            }
            if (txtDongia.Text.Trim().Length == 0)
            {
                txtThanhtien.Text = "";
            }
        }

        private void endDate_ValueChanged(object sender, EventArgs e)
        {
            if (txtDongia.Text.Trim().Length > 0 && startDate.Value.Date == endDate.Value.Date)
            {
                txtThanhtien.Text = txtDongia.Text;
            }


            if (txtDongia.Text.Trim().Length > 0 && startDate.Value.Date != endDate.Value.Date)
            {
                TimeSpan khoangThoiGian = endDate.Value.Date - startDate.Value.Date;

                decimal a = decimal.Parse(txtDongia.Text.ToString());
                int b = khoangThoiGian.Days + 1;
                decimal c = a * b;
                txtThanhtien.Text = c.ToString();
            }
            if (txtDongia.Text.Trim().Length == 0)
            {
                txtThanhtien.Text = "";
            }
        }

        private void startDate_ValueChanged(object sender, EventArgs e)
        {
            if (txtDongia.Text.Trim().Length > 0 && startDate.Value.Date == endDate.Value.Date)
            {
                txtThanhtien.Text = txtDongia.Text;
            }


            if (txtDongia.Text.Trim().Length > 0 && startDate.Value.Date != endDate.Value.Date)
            {
                TimeSpan khoangThoiGian = endDate.Value.Date - startDate.Value.Date;

                decimal a = decimal.Parse(txtDongia.Text.ToString());
                int b = khoangThoiGian.Days + 1;
                decimal c = a * b;
                txtThanhtien.Text = c.ToString();
            }
            if (txtDongia.Text.Trim().Length == 0)
            {
                txtThanhtien.Text = "";
            }
        }
    }
}
