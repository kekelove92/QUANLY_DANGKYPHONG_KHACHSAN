using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmChitietHD : Form
    {
        string MaHD;
        string strSQL;
        string Tongtien;
        DateTime start;
        DateTime end;
        public frmChitietHD(string s1,string s2, DateTime d1, DateTime d2)
        {
            InitializeComponent();
            MaHD = s1;
            Tongtien = s2;
            strSQL = "vwChitietHD where [Mã HD] = " + MaHD;
            start = d1;
            end = d2;
        }

        Global_Function gf = new Global_Function();
        
        
        private void frmChitietHD_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrChitietHD);

            cbLoaiDV.Items.Add("Thuê phòng");
            cbLoaiDV.Items.Add("Ăn uống");
            cbLoaiDV.Items.Add("Bể bơi");
            cbLoaiDV.Items.Add("Giải trí");
            cbLoaiDV.SelectedIndex = 0;

            gf.HienthiDulieutrenComboBox("Dichvu_Thuephong", "MaDV", "TenDV", cbTenDV);
            txtMaHD.Text = MaHD;
            txtTongHD.Text = Tongtien;
        }





        private void cbLoaiDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoaiDV.SelectedIndex == 0)
            {
                gf.HienthiDulieutrenComboBox("Dichvu_Thuephong", "MaDV", "TenDV", cbTenDV);
                return;
            }
            if (cbLoaiDV.SelectedIndex == 1)
            {
                gf.HienthiDulieutrenComboBox("Dichvu_Anuong", "MaDV", "TenDV", cbTenDV);
                return;
            }
            if(cbLoaiDV.SelectedIndex == 2)
            {
                gf.HienthiDulieutrenComboBox("Dichvu_Beboi", "MaDV", "TenDV", cbTenDV);
                return;
            }
            if(cbLoaiDV.SelectedIndex == 3)
            {
                gf.HienthiDulieutrenComboBox("Dichvu_Giaitri", "MaDV", "TenDV", cbTenDV);
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtSoluong.Text.Trim().Length <=0)
            {
                MessageBox.Show("Vui lòng nhập số lượng!", "Thông báo");
                return;
            }
            if(gf.KiemtraDL_SoNguyen(txtSoluong.Text)==false)
            {
                MessageBox.Show("Vui lòng nhập số lượng là số nguyên!", "Thông báo");
                return;
            }

            if (txtMaCTHD.Text.Trim().Length > 0)
            {
                MessageBox.Show("Mã chi tiết hóa đơn đã tồn tại! Vui lòng click reload.", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("ChitietHD_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                cmd.Parameters.AddWithValue("@MaDV", int.Parse(cbTenDV.SelectedValue.ToString()));
                cmd.Parameters.AddWithValue("@Ngaysd", dtpNgaysd.Value.Date);
                cmd.Parameters.AddWithValue("@Soluong", txtSoluong.Text);
                cmd.Parameters.AddWithValue("@created_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrChitietHD);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Thêm dịch vụ vào hóa đơn thành công!", "Thông báo");
            SqlCommand cmd2 = new SqlCommand("SELECT SUM(TongTienThanhTien) FROM tblHoaDonChiTiet WHERE MaHD = @MaHD", gf.cnn);
            cmd2.Parameters.AddWithValue("@MaHD", MaHD);
            object result = cmd2.ExecuteScalar();
            txtTongHD.Text = (result != null) ? result.ToString() : "0";
            txtSoluong.Clear();
            txtMaCTHD.Clear();
            cbLoaiDV.SelectedIndex = 0;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtMaCTHD.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn Dịch vụ cần sửa!", "Thông báo");
                return; }

            if (txtGia.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng!", "Thông báo");
                return;
            }

            if (gf.KiemtraDL_SoNguyen(txtGia.Text) == false)
            {
                MessageBox.Show("Vui lòng nhập số lượng là số nguyên!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("ChitietHD_update", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaCHTH", txtMaCTHD.Text);
                cmd.Parameters.AddWithValue("@MaDV", int.Parse(cbTenDV.SelectedValue.ToString()));
                cmd.Parameters.AddWithValue("@Ngaysd", dtpNgaysd.Value.Date);
                cmd.Parameters.AddWithValue("@Soluong", txtSoluong.Text);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrChitietHD);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Sửa dịch vụ trong hóa đơn thành công!", "Thông báo");
            SqlCommand cmd2 = new SqlCommand("SELECT SUM(TongTienThanhTien) FROM tblHoaDonChiTiet WHERE MaHD = @MaHD", gf.cnn);
            cmd2.Parameters.AddWithValue("@MaHD", MaHD);
            object result = cmd2.ExecuteScalar();
            txtTongHD.Text = (result != null) ? result.ToString() : "0";
            txtSoluong.Clear();
            txtMaCTHD.Clear();
            cbLoaiDV.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtMaCTHD.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn Dịch vụ cần xóa!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("ChitietHD_delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaCTHD", txtMaCTHD.Text);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrChitietHD);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Xóa dịch vụ trong hóa đơn thành công!", "Thông báo");
            txtSoluong.Clear();
            txtMaCTHD.Clear();
            cbLoaiDV.SelectedIndex = 0;

        }

        private void dgrChitietHD_Click(object sender, EventArgs e)
        {
            if(dgrChitietHD.Rows.Count <= 0)
                return;
            txtMaCTHD.Text = dgrChitietHD.CurrentRow.Cells[0].Value.ToString();
            cbTenDV.Text = dgrChitietHD.CurrentRow.Cells[1].Value.ToString();
            txtGia.Text = dgrChitietHD.CurrentRow.Cells[2].Value.ToString();
            txtSoluong.Text = dgrChitietHD.CurrentRow.Cells[3].Value.ToString();
            txtThanhtien.Text = dgrChitietHD.CurrentRow.Cells[4].Value.ToString();
            dtpNgaysd.Text = dgrChitietHD.CurrentRow.Cells[6].Value.ToString();

        }

        private void btnXuatHD_Click(object sender, EventArgs e)
        {
            frmXuathoadon frm = new frmXuathoadon(MaHD,start,end);
            frm.ShowDialog();
        }

        private void cbTenDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!gf.KetnoiCSDL())
                    return;

                // Nếu SelectedValue null thì thoát
                if (cbTenDV.SelectedValue == null)
                {
                    txtGia.Text = "";
                    return;
                }

                // Convert SelectedValue sang int
                if (int.TryParse(cbTenDV.SelectedValue.ToString(), out int MaDV))
                {
                    SqlCommand cmd = new SqlCommand("SELECT DonGia FROM tblDichvu WHERE MaDV = @MaDV", gf.cnn);
                    cmd.Parameters.AddWithValue("@MaDV", MaDV);

                    object result = cmd.ExecuteScalar();
                    txtGia.Text = (result != null) ? result.ToString() : "";
                    cmd.Dispose();
                }
                else
                {
                    txtGia.Text = "";
                }               
               
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Thông báo");
            }
        }

        private void txtSoluong_TextChanged(object sender, EventArgs e)
        {
            if (txtGia.Text.Trim().Length > 0 && txtSoluong.Text.Trim().Length > 0 && gf.KiemtraDL_SoNguyen(txtSoluong.Text) == true)
            {
                decimal a = decimal.Parse(txtGia.Text) * int.Parse(txtSoluong.Text);
                txtThanhtien.Text = a.ToString();
            }
            if (txtSoluong.Text.Trim().Length == 0)
            {
                txtThanhtien.Text = "";
            }    

        }
    }
}
