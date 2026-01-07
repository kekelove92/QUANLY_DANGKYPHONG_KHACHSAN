using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;


namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    public partial class frmBaocaoDichvu : Form
    {
        DateTime start;
        DateTime end;
        string Nguoiki = "";
        string MaNV = "";
       

        public frmBaocaoDichvu(DateTime s1, DateTime s2, string s3, string s4)
        {
            InitializeComponent();
            start = s1;
            end = s2;
            Nguoiki = s3;
            MaNV = s4;
        }

        private void BaocaoDichvu_Load(object sender, EventArgs e)
        {
            ReportDocument rpt = new ReportDocument();
            string path = Application.StartupPath + @"\Reports\rptBaocaodichvu.rpt";       // sửa đường dẫn đến file báo cáo
            rpt.Load(path);


            CrystalDecisions.Shared.TableLogOnInfo logonInfo = new CrystalDecisions.Shared.TableLogOnInfo();
            logonInfo.ConnectionInfo.ServerName = ".\\SQLEXPRESS01";
            logonInfo.ConnectionInfo.DatabaseName = "QLKS";
            logonInfo.ConnectionInfo.IntegratedSecurity = true;




            rpt.DataDefinition.GroupSelectionFormula =
               "DateValue({baocao_dichvu.Ngày sử dụng}) >= Date(" + start.Year + "," + start.Month + "," + start.Day + ")" +
               " AND DateValue({baocao_dichvu.Ngày sử dụng}) <= Date(" + end.Year + "," + end.Month + "," + end.Day + ")";


            foreach (CrystalDecisions.CrystalReports.Engine.Table t in rpt.Database.Tables)
            {
                t.ApplyLogOnInfo(logonInfo);
            }

            for (int i = 0; i < rpt.DataDefinition.FormulaFields.Count; i++)
            {
                switch (rpt.DataDefinition.FormulaFields[i].Name)
                {
                    case "Tennguoiki":
                        rpt.DataDefinition.FormulaFields[i].Text = "'" + Nguoiki.Replace("'", "''") + "'";
                        break;
                    case "MaNV":
                        rpt.DataDefinition.FormulaFields[i].Text = "'" + MaNV.Replace("'", "''") + "'";
                        break;
                    case "startdate":
                        rpt.DataDefinition.FormulaFields[i].Text = "'" + start.ToShortDateString() + "'";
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
