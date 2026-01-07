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
    public partial class frmNhansu : Form
    {
        public frmNhansu()
        {
            InitializeComponent();
        }
        Global_Function gf = new Global_Function();
        string strSQL = "vwNhansu";

        private void frmNhansu_Load(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, drgNhansu);
            cbChucvu.Items.Add("Quản lý");
            cbChucvu.Items.Add("Nhân viên");
            cbChucvu.SelectedIndex = 0;
            cbGioitinh.Items.Add("Nam");
            cbGioitinh.Items.Add("Nữ");
            cbGioitinh.SelectedIndex = 0;
            cbTrangthai.Items.Add("Đang làm");
            cbTrangthai.Items.Add("Đã nghỉ");
            cbTrangthai.Items.Add("Nghỉ hưu");
            cbTrangthai.Items.Add("Nghỉ thai sản");
            cbTrangthai.SelectedIndex = 0;
            cbDieukien.Items.Add(label3.Text);//Mã nhân sự
            cbDieukien.Items.Add(label4.Text);//Họ và tên
            cbDieukien.Items.Add(label5.Text);//CCCD
            cbDieukien.Items.Add(label6.Text);//SĐT
            cbDieukien.Items.Add(label7.Text);//Giới tính
            cbDieukien.Items.Add(label14.Text);//Chức vụ
            cbDieukien.Items.Add(label13.Text);//Trạng thái
            cbDieukien.SelectedIndex = 0;


            SqlCommand cd = new SqlCommand("SELECT ChucVu FROM tblNhanvien WHERE MaNV = @MaNV", gf.cnn);
            cd.Parameters.AddWithValue("@MaNV", Global_Function.Instance.Username);
            object result = cd.ExecuteScalar();
            string a = (result != null) ? result.ToString() : "";
            string b = "Nhân viên";
            cd.Dispose();
            if(a == b)
            {
                btnSua.Visible = false;
                btnThem.Visible = false;
                btnXoa.Visible = false;
            }    


        }


        private void drgNhansu_Click(object sender, EventArgs e)
        {
            if (drgNhansu.Rows.Count <= 0)
                return;
            txtMaNS.Text = drgNhansu.CurrentRow.Cells[0].Value.ToString();
            txtTenNS.Text = drgNhansu.CurrentRow.Cells[1].Value.ToString();
            txtCCCDNS.Text = drgNhansu.CurrentRow.Cells[2].Value.ToString();
            txtSDT.Text = drgNhansu.CurrentRow.Cells[3].Value.ToString();
            txtLuongcb.Text = drgNhansu.CurrentRow.Cells[4].Value.ToString();
            cbChucvu.Text = drgNhansu.CurrentRow.Cells[5].Value.ToString();
            cbGioitinh.Text = drgNhansu.CurrentRow.Cells[6].Value.ToString();
            dtpNgaysinh.Text = drgNhansu.CurrentRow.Cells[7].Value.ToString();
            dtpVaolam.Text = drgNhansu.CurrentRow.Cells[8].Value.ToString();
            txtPhucap.Text = drgNhansu.CurrentRow.Cells[9].Value.ToString();
            cbTrangthai.Text = drgNhansu.CurrentRow.Cells[10].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(txtCCCDNS.Text.Trim().Length==0 || txtTenNS.Text.Trim().Length==0)
            { 
                MessageBox.Show("Chưa nhập đủ Tên nhân sự/CCCD!", "Thông báo");
                return;
            }
           
            if(gf.KiemtraDL_Decimal(txtLuongcb.Text)==false || gf.KiemtraDL_Decimal(txtPhucap.Text)==false)
            {
                MessageBox.Show("Lương cơ bản/phụ cấp phải là số thực!", "Thông báo");
                return;
            }

            if (gf.KiemtrDL_Trunglap(strSQL,"CCCD", txtCCCDNS.Text)==true)
            {
                MessageBox.Show("CCCD đã tồn tại!", "Thông báo");
                return;
            }

            try
            { if(gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Nhansu_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Hoten", txtTenNS.Text);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCDNS.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@luongcb", txtLuongcb.Text);
                cmd.Parameters.AddWithValue("@Chucvu", cbChucvu.Text);
                cmd.Parameters.AddWithValue("@Gioitinh", cbGioitinh.Text);
                cmd.Parameters.AddWithValue("@Ngaysinh", dtpNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@Ngayvaolam", dtpVaolam.Value.Date);
                cmd.Parameters.AddWithValue("@Phucap", txtPhucap.Text);
                cmd.Parameters.AddWithValue("@Trangthai", cbTrangthai.Text);
                cmd.Parameters.AddWithValue("@Created_by", Global_Function.Instance.Username);
                cmd.Parameters.AddWithValue("@Update_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, drgNhansu);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            
            MessageBox.Show("Thêm nhân sự thành công!", "Thông báo");
            txtCCCDNS.Clear();
            txtTenNS.Clear();
            txtSDT.Clear();
            txtLuongcb.Clear();
            txtPhucap.Clear();
            txtMaNS.Clear();
            cbChucvu.SelectedIndex = 0;
            cbGioitinh.SelectedIndex = 0;
            cbTrangthai.SelectedIndex = 0;
            dtpNgaysinh.Value = DateTime.Now;
            dtpVaolam.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if( txtMaNS.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa chọn nhân sự cần sửa!", "Thông báo");
                return;
            }
            if (txtCCCDNS.Text.Trim().Length == 0 || txtTenNS.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa nhập đủ Tên nhân sự/CCCD!", "Thông báo");
            }
            if (gf.KiemtraDL_Decimal(txtLuongcb.Text) == false || gf.KiemtraDL_Decimal(txtPhucap.Text) == false)
            {
                MessageBox.Show("Lương cơ bản/phụ cấp phải là số thực!", "Thông báo");
                return;
            }
            try
            {
                if(gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Nhansu_update", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNV", int.Parse(txtMaNS.Text));
                cmd.Parameters.AddWithValue("@Hoten", txtTenNS.Text);
                cmd.Parameters.AddWithValue("@CCCD", txtCCCDNS.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@luongcb", txtLuongcb.Text);
                cmd.Parameters.AddWithValue("@Chucvu", cbChucvu.Text);
                cmd.Parameters.AddWithValue("@Gioitinh", cbGioitinh.Text);
                cmd.Parameters.AddWithValue("@Ngaysinh", dtpNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@Ngayvaolam", dtpVaolam.Value.Date);
                cmd.Parameters.AddWithValue("@Phucap", txtPhucap.Text);
                cmd.Parameters.AddWithValue("@Trangthai", cbTrangthai.Text);
                cmd.Parameters.AddWithValue("@Update_by", Global_Function.Instance.Username);
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, drgNhansu);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Sửa nhân sự thành công!", "Thông báo");    
            txtCCCDNS.Clear();
            txtTenNS.Clear();
            txtSDT.Clear();
            txtLuongcb.Clear();
            txtPhucap.Clear();
            txtMaNS.Clear();
            cbChucvu.SelectedIndex = 0;
            cbGioitinh.SelectedIndex = 0;
            cbTrangthai.SelectedIndex = 0;
            dtpNgaysinh.Value = DateTime.Now;
            dtpVaolam.Value = DateTime.Now;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if( txtMaNS.Text.Trim().Length == 0)
            {
                MessageBox.Show("Chưa chọn nhân sự cần xóa!", "Thông báo");
                return;
            }
            try
            {
                if(gf.KetnoiCSDL() == false)
                    return;
                SqlCommand cmd = new SqlCommand("Nhansu_delete", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNV", int.Parse(txtMaNS.Text));
                cmd.ExecuteNonQuery();
                gf.HienthiDLtrenDTGV(strSQL, drgNhansu);
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return;
            }
            MessageBox.Show("Xóa nhân sự thành công!", "Thông báo");
            txtCCCDNS.Clear();
            txtTenNS.Clear();
            txtSDT.Clear();
            txtLuongcb.Clear();
            txtPhucap.Clear();
            txtMaNS.Clear();
            cbChucvu.SelectedIndex = 0;
            cbGioitinh.SelectedIndex = 0;
            cbTrangthai.SelectedIndex = 0;
            dtpNgaysinh.Value = DateTime.Now;
            dtpVaolam.Value = DateTime.Now;
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string s = strSQL;
            if(cbDieukien.SelectedIndex==0)
            {
                s=s + " where [Mã nhân sự] =" + int.Parse(txtTimkiem.Text);
            }
            if(cbDieukien.SelectedIndex==1)
            {
                s = s + " where [Họ và tên] like N'%" + txtTimkiem.Text + "%'";
            }
            if(cbDieukien.SelectedIndex == 2)
            {
                s = s + " where [CCCD] like N'%" + txtTimkiem.Text + "%'";
            }
            if(cbDieukien.SelectedIndex == 3)
            {
                s = s + " where [SĐT] like N'%" + txtTimkiem.Text + "%'";
            }
            if(cbDieukien.SelectedIndex == 4)
            {
                s = s + " where [Giới tính] = N'" + txtTimkiem.Text + "'";
            }
            if(cbDieukien.SelectedIndex == 5)
            {
                s = s + " where [Chức vụ] = N'" + txtTimkiem.Text + "'";
            }
            if(cbDieukien.SelectedIndex == 6)
            {
                s = s + " where [Trạng thái làm việc] = N'" + txtTimkiem.Text + "'";
            }
            gf.HienthiDLtrenDTGV(s, drgNhansu);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, drgNhansu);
            cbDieukien.SelectedIndex = 0;
            txtTimkiem.Clear();
            txtCCCDNS.Clear();
            txtTenNS.Clear();
            txtSDT.Clear();
            txtLuongcb.Clear();
            txtPhucap.Clear();
            txtMaNS.Clear();
            cbChucvu.SelectedIndex = 0;
            cbGioitinh.SelectedIndex = 0;
            cbTrangthai.SelectedIndex = 0;
            dtpNgaysinh.Value = DateTime.Now;
            dtpVaolam.Value = DateTime.Now;
        }
    }
}
