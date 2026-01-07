using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmDichvu : Form
    {
        public frmDichvu()
        {
            InitializeComponent();
        }

        Global_Function gf = new Global_Function();
        string strSQL = "vwDichvu";

        private void button4_Click(object sender, EventArgs e)
        {
            frmXuhuongdungDV xuHuongDungDV = new frmXuhuongdungDV();
            xuHuongDungDV.Show();
        }

        private void frmDichvu_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL,dgrDichvu);

            cbTimkiem.Items.Add(label3.Text);
            cbTimkiem.Items.Add(label4.Text);
            cbTimkiem.Items.Add(label5.Text);
            cbTimkiem.SelectedIndex = 0;

            cbLoaiDV.Items.Add("Thuê phòng");
            cbLoaiDV.Items.Add("Ăn uống");
            cbLoaiDV.Items.Add("Bể bơi");
            cbLoaiDV.Items.Add("Giải trí");
            cbLoaiDV.SelectedIndex = 0;
        }

        private void dgrDichvu_Click(object sender, EventArgs e)
        {
            if (dgrDichvu.Rows.Count <= 0)
                return;
            txtMaDv.Text = dgrDichvu.CurrentRow.Cells[0].Value.ToString();
            txtTenDV.Text = dgrDichvu.CurrentRow.Cells[1].Value.ToString();
            cbLoaiDV.Text = dgrDichvu.CurrentRow.Cells[2].Value.ToString();
            txtGia.Text = dgrDichvu.CurrentRow.Cells[3].Value.ToString();
            txtSolan.Text = dgrDichvu.CurrentRow.Cells[4].Value.ToString();
            txtDoanhthu.Text = dgrDichvu.CurrentRow.Cells[5].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(txtTenDV.Text.Trim().Length == 0 || txtGia.Text.Trim().Length ==0)
            {
                MessageBox.Show("Vui lòng nhập Tên dịch vụ/Giá thành!", "Thông báo");
                return;
            }
            if(gf.KiemtraDL_Decimal(txtGia.Text)==false)
            {
                MessageBox.Show("Vui lòng nhập lại giá!", "Thông báo");
                return;
            }
            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Dichvu_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoaiDV", cbLoaiDV.Text);
                cmd.Parameters.AddWithValue("@TenDV", txtTenDV.Text);
                cmd.Parameters.AddWithValue("@Dongia", txtGia.Text);
                cmd.Parameters.AddWithValue("@created_by", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@updated_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrDichvu);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Thêm dịch vụ thành công!", "Thông báo");
            txtMaDv.Clear(); 
            txtTenDV.Clear();
            txtGia.Clear();
            cbLoaiDV.SelectedIndex = 0;
            txtSolan.Clear(); 
            txtDoanhthu.Clear();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaDv.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn Mã dịch vụ!", "Thông báo");
                return;
            }

            if (txtTenDV.Text.Trim().Length == 0 || txtGia.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng nhập Tên dịch vụ/Giá thành!", "Thông báo");
                return;
            }
            if (gf.KiemtraDL_Decimal(txtGia.Text) == false)
            {
                MessageBox.Show("Vui lòng nhập lại giá!", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Dichvu_update", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDV", int.Parse(txtMaDv.Text));
                cmd.Parameters.AddWithValue("@LoaiDV", cbLoaiDV.Text);
                cmd.Parameters.AddWithValue("@TenDV", txtTenDV.Text);
                cmd.Parameters.AddWithValue("@Dongia", txtGia.Text);
                cmd.Parameters.AddWithValue("@updated_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrDichvu);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Sửa dịch vụ thành công!", "Thông báo");
            txtMaDv.Clear();
            txtTenDV.Clear();
            txtGia.Clear();
            cbLoaiDV.SelectedIndex = 0;
            txtSolan.Clear();
            txtDoanhthu.Clear();

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaDv.Text.Trim().Length == 0)
            {
                MessageBox.Show("Vui lòng chọn Mã dịch vụ!", "Thông báo");
                return;
            }

            try
            {
                if (gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Dichvu_delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDV", int.Parse(txtMaDv.Text));
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, dgrDichvu);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Xóa dịch vụ thành công!", "Thông báo");
            txtMaDv.Clear();
            txtTenDV.Clear();
            txtGia.Clear();
            cbLoaiDV.SelectedIndex = 0;
            txtSolan.Clear();
            txtDoanhthu.Clear();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string s = strSQL;
            if (cbTimkiem.SelectedIndex == 0)
            {
                s = s + " where [Mã dịch vụ] =" + int.Parse(txtNhaptimkiem.Text);
            }
            if (cbTimkiem.SelectedIndex == 1)
            {
                s = s + " where [Loại dịch vụ] = N'" + txtNhaptimkiem.Text + "'";
            }
            if (cbTimkiem.SelectedIndex == 2)
            {
                s = s + " where [Tên dịch vụ] like N'%" + txtNhaptimkiem.Text + "%'";
            }

            gf.HienthiDLtrenDTGV(s, dgrDichvu);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, dgrDichvu);
            cbTimkiem.SelectedIndex = 0;
            txtNhaptimkiem.Clear();
            txtMaDv.Clear();
            txtTenDV.Clear();
            txtGia.Clear();
            cbLoaiDV.SelectedIndex = 0;
            txtSolan.Clear();
            txtDoanhthu.Clear();
        }
    }
}
