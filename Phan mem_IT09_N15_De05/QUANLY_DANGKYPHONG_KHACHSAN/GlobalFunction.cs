using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    internal class Global_Function
    {
        public string strcnn = @"Data Source=.\SQLEXPRESS01;Initial Catalog=QLKS;Integrated Security=True";
        public SqlConnection cnn = new SqlConnection();
        public string Username;
        private static Global_Function _instance;
        public static Global_Function Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new Global_Function();
                return _instance;
            }
        }

        //Kiểm tra kết nối CSDL
        public bool KetnoiCSDL()
        {
            try
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
                cnn.ConnectionString = strcnn;
                cnn.Open();
            }
            catch (Exception e)
            { MessageBox.Show(e.Message, "Thông báo"); return false; }
            return true;
        }


        //Hiển thị dữ liệu lên DataGridView
        public void HienthiDLtrenDTGV(string strSQL, DataGridView drg)
        {
            if (!KetnoiCSDL())
                return;

            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM " + strSQL, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                drg.DataSource = dt;

                // Đo tổng chiều rộng thực tế
                int totalColumnWidth = 0;
                drg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                foreach (DataGridViewColumn col in drg.Columns)
                {
                    totalColumnWidth += col.Width;
                }

                // Nếu cột nhỏ hơn bảng => fill cho đẹp
                if (totalColumnWidth < drg.Width)
                {
                    drg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                else
                {
                    drg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    drg.ScrollBars = ScrollBars.Both;
                }
            }
            catch
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu!", "Thông báo");
            }
        }



        //Kiểm tra dữ liệu nhập vào
        public bool KiemtraDl_Sothuc(string strSo)
        {
            try { float.Parse(strSo); }
            catch { return false; }
            return true;
        }
        public bool KiemtraDL_Decimal(string strSo)
        {
            try { decimal.Parse(strSo); }
            catch { return false; }
            return true;
        }

        public bool KiemtraDL_SoNguyen(string strSo)
        {
            try { int.Parse(strSo); }
            catch { return false; }
            return true;
        }

        public bool KiemtrDL_Ngaythang(string strNgay)
        {
            try { DateTime.Parse(strNgay); }
            catch { return false; }
            return true;
        }

        //Kiểm tra trùng lặp dữ liệu đối với dũ liệu text
        public bool KiemtrDL_Trunglap(string strSQl, string Thuoctinh, string Text)
        {

            if (KetnoiCSDL() == false)
                return false;

            try
            {
                string query = "Select * from " + strSQl + " where " + Thuoctinh + " = " + " \'" + Text + "\' ";
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                da.Dispose();
                return dt.Rows.Count > 0;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return false;
            }
        }

        public bool KiemtrDL_Trunglapint(string strSQl, string Thuoctinh, int giatri)
        {

            if (KetnoiCSDL() == false)
                return false;

            try
            {
                string query = "Select * from " + strSQl + " where " + Thuoctinh + " = "  + giatri;
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                da.Dispose();
                return dt.Rows.Count > 0;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return false;
            }
        }

        //Xóa dữ liệu trong bảng
        public void XoaDL(string TenThutuc, string thamso, string giatri)
        {
            if (KetnoiCSDL() == false)
                return;
            try
            {
                SqlCommand cmd = new SqlCommand(TenThutuc, cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(thamso, giatri);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("Lỗi xóa dữ liệu", "Thông báo");
            }
        }

        //Kiểm tra dữ liệu tồn tại
        public bool KiemtraDL_Tontai(string strSQL, string Thuoctinh1, string Text1)
        {
            if (KetnoiCSDL() == false)
                return false;
            try
            {
                string query = "Select * from " + strSQL + " where " + Thuoctinh1 + " = " + " \'" + Text1 + "\' ";
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                da.Dispose();
                return dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return false;
            }
        }

        public void HienthiDulieutrenComboBox(string sTenbang, string sTenCotKhoa, string sTenCotHienthi, ComboBox cbo)
        {
            if (KetnoiCSDL() == false)
                return;
            string strSQL = "Select " + sTenCotKhoa + "," + sTenCotHienthi + " From "+sTenbang;
            SqlDataAdapter da = new SqlDataAdapter(strSQL, cnn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cbo.DataSource = dt;
            if (dt.Rows.Count < 0)
            {
                cbo.DisplayMember = "";
            }    
            cbo.DisplayMember = sTenCotHienthi;
            cbo.ValueMember = sTenCotKhoa;
            da.Dispose();
        }

        public int DemSoDong(string tableName)     // kiểm tra dữ liệu bảng nhân viên ban đầu
        {
            if (KetnoiCSDL() == false)
                return 0;
            try
            {
                string query = "Select count (*) from " + tableName;
                SqlCommand cmd = new SqlCommand(query, cnn);
                int count = (int)cmd.ExecuteScalar();
                return count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
                return 0;
            }
        }

        public int Tong_groupby(string tableName,int MaDV)
        {
            
            if (KetnoiCSDL() == false)
                return -1;
            try
            {   string sql = "Select * from " + tableName + " where MaDV = " + MaDV;
                SqlDataAdapter da = new SqlDataAdapter(sql, cnn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                int a = int.Parse(dt.Rows[0]["Số lượt sử dụng"].ToString());
                da.Dispose();
                dt.Dispose();
                return a;
            }
            catch
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu!", "Thông báo");
                return -1;
            }
        }



    }

}
