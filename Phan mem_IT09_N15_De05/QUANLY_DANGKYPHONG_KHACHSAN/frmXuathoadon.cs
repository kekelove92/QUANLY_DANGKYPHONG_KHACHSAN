using CrystalDecisions.CrystalReports.Engine;
using QUANLY_DANGKYPHONG_KHACHSAN.Reports;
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
    public partial class frmXuathoadon : Form
    {
        string MaHD = "";
        DateTime start;
        DateTime end;
        public frmXuathoadon(string s1, DateTime d1, DateTime d2)
        {
            InitializeComponent();
            MaHD = s1;
            start = d1;
            end = d2;
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            ReportDocument rpt = new ReportDocument();
            //Thay bằng đường dẫn trên máy local
            string path1 = Application.StartupPath + @"\Reports\rptXuathoadon.rpt";       // sửa đường dẫn đến file báo cáo
            rpt.Load(path1);


            CrystalDecisions.Shared.TableLogOnInfo logonInfo = new CrystalDecisions.Shared.TableLogOnInfo();
            logonInfo.ConnectionInfo.ServerName = ".\\SQLEXPRESS01";
            logonInfo.ConnectionInfo.DatabaseName = "QLKS";
            logonInfo.ConnectionInfo.IntegratedSecurity = true;




            rpt.DataDefinition.GroupSelectionFormula = "{vwXuathoadon.Mã hóa đơn} = " + MaHD;


            foreach (CrystalDecisions.CrystalReports.Engine.Table t in rpt.Database.Tables)
            {
                t.ApplyLogOnInfo(logonInfo);
            }

            for (int i = 0; i < rpt.DataDefinition.FormulaFields.Count; i++)
            {
                switch (rpt.DataDefinition.FormulaFields[i].Name)
                {
                    case "MaHD":
                        rpt.DataDefinition.FormulaFields[i].Text = "'" + MaHD.Replace("'", "''") + "'";
                        break;
                    case "startdate":
                        rpt.DataDefinition.FormulaFields[i].Text = "'" +start.ToShortDateString() + "'";
                        break;
                    case "enddate":
                        rpt.DataDefinition.FormulaFields[i].Text = "'" + end.ToShortDateString() + "'";
                        break;
                }
            }

                        // Hiển thị báo cáo trong CrystalReportViewer
                        rpt.VerifyDatabase();
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();
        }
    }
}
