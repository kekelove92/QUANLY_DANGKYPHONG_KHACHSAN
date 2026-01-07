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
    public partial class frmXuhuongdungDV : Form
    {
        public frmXuhuongdungDV()
        {
            InitializeComponent();
        }
        Global_Function gf = new Global_Function();
        private void button2_Click(object sender, EventArgs e)
        {
            DateTime start = dateTimePicker1.Value;
            DateTime end = dateTimePicker2.Value;
            string nguoiky = txtNguoiki.Text;

            if (!gf.KetnoiCSDL())
                return;
            try
            {
                //Mã nhân viên
                string MaNV;
                SqlCommand cmd = new SqlCommand("SELECT MaNV FROM tblNhanvien WHERE CCCD = @Username", gf.cnn);
                cmd.Parameters.AddWithValue("@Username", Global_Function.Instance.Username);
                object result = cmd.ExecuteScalar();
                MaNV = (result != null) ? result.ToString() : "";
                cmd.Dispose();
          
                frmBaocaoDichvu xhdv = new frmBaocaoDichvu(start, end, nguoiky, MaNV);
                xhdv.ShowDialog();

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Thông báo"); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
