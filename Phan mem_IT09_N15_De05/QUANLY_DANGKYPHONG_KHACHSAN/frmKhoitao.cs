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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmKhoitao : Form
    {
        public frmKhoitao()
        {
            InitializeComponent();
        }
        private void frmKhoitao_Load(object sender, EventArgs e)
        {
            radNam.Checked = true; // Mặc định chọn Nam
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu không để trống
            if (string.IsNullOrWhiteSpace(txtHoten.Text) ||
                string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            // 2. Kiểm tra ngày sinh
            DateTime ngaysinh;
            if (!DateTime.TryParse(dtpNgaysinh.Text, out ngaysinh))
            {
                MessageBox.Show("Ngày sinh không hợp lệ!", "Thông báo");
                return;
            }

            // 3. Lấy giới tính từ radio button
            string gioiTinh = radNam.Checked ? "Nam" : "Nữ";

            // 4. Ghi vào DB bằng cnn từ Global_Function
            Global_Function gf = new Global_Function();
            if (!gf.KetnoiCSDL()) return;

            try
            {
                SqlCommand cmd = new SqlCommand("Nhansu_insert", gf.cnn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Giá trị lấy từ form
                cmd.Parameters.AddWithValue("@Hoten", txtHoten.Text.Trim());
                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text.Trim());
                cmd.Parameters.AddWithValue("@Gioitinh", radNam.Checked ? "Nam" : "Nữ");
                cmd.Parameters.AddWithValue("@Ngaysinh", dtpNgaysinh.Value.Date);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                // Giá trị mặc định
                cmd.Parameters.AddWithValue("@ChucVu", "Quản lý");
                cmd.Parameters.AddWithValue("@Ngayvaolam", DateTime.Now.Date);
                cmd.Parameters.AddWithValue("@luongcb", 0);
                cmd.Parameters.AddWithValue("@Phucap", 0);
                cmd.Parameters.AddWithValue("@Trangthai", "Đang làm");
                cmd.Parameters.AddWithValue("@Created_by", "Quanly");
                cmd.Parameters.AddWithValue("@Update_by", "Quanly");

                cmd.ExecuteNonQuery();
                MessageBox.Show("Khởi tạo thành công Quản lý!", "Thông báo");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message, "Thông báo");
            }
            finally
            {
                gf.cnn.Close();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)       
        {
            txtHoten.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            radNam.Checked = true;
            dtpNgaysinh.Value = DateTime.Now;
            txtHoten.Focus();
        }
    }

}
