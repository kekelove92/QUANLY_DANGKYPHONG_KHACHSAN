using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmTrangchu : Form
    {
        public frmTrangchu()
        {
            InitializeComponent();
        }
        Global_Function gf = new Global_Function();
        string strSQL = "vwDangky_homnay";

        private void frmTrangchu_Load_1(object sender, EventArgs e)
        {
            gf.HienthiDLtrenDTGV(strSQL, drgDatphonghomnay);
        }
    }
}
