namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    partial class frmBack
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuTrangchu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLKH = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDP = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDSKH = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLHD = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLDVP = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDV = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLNS = new System.Windows.Forms.ToolStripMenuItem();
            this.pnBack = new System.Windows.Forms.Panel();
            this.Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuTrangchu,
            this.menuQLKH,
            this.menuQLHD,
            this.menuQLDVP,
            this.menuQLNS});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(884, 24);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuTrangchu
            // 
            this.menuTrangchu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Exit});
            this.menuTrangchu.Name = "menuTrangchu";
            this.menuTrangchu.Size = new System.Drawing.Size(72, 20);
            this.menuTrangchu.Text = "Trang chủ";
            this.menuTrangchu.Click += new System.EventHandler(this.menuTrangchu_Click);
            // 
            // menuQLKH
            // 
            this.menuQLKH.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDP,
            this.menuDSKH});
            this.menuQLKH.Name = "menuQLKH";
            this.menuQLKH.Size = new System.Drawing.Size(126, 20);
            this.menuQLKH.Text = "Quản lý Khách hàng";
            // 
            // menuDP
            // 
            this.menuDP.Name = "menuDP";
            this.menuDP.Size = new System.Drawing.Size(195, 22);
            this.menuDP.Text = "Đặt phòng";
            this.menuDP.Click += new System.EventHandler(this.menuDP_Click);
            // 
            // menuDSKH
            // 
            this.menuDSKH.Name = "menuDSKH";
            this.menuDSKH.Size = new System.Drawing.Size(195, 22);
            this.menuDSKH.Text = "Danh sách Khách hàng";
            this.menuDSKH.Click += new System.EventHandler(this.menuDSKH_Click);
            // 
            // menuQLHD
            // 
            this.menuQLHD.Name = "menuQLHD";
            this.menuQLHD.Size = new System.Drawing.Size(109, 20);
            this.menuQLHD.Text = "Quản lý Hóa đơn";
            this.menuQLHD.Click += new System.EventHandler(this.menuQLHD_Click);
            // 
            // menuQLDVP
            // 
            this.menuQLDVP.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPhong,
            this.menuDV});
            this.menuQLDVP.Name = "menuQLDVP";
            this.menuQLDVP.Size = new System.Drawing.Size(156, 20);
            this.menuQLDVP.Text = "Quản lý Phòng và Dịch vụ";
            // 
            // menuPhong
            // 
            this.menuPhong.Name = "menuPhong";


            this.menuPhong.Size = new System.Drawing.Size(169, 22);
            this.menuPhong.Text = "Thông tin Phòng";
            this.menuPhong.Click += new System.EventHandler(this.menuPhong_Click);
            // 
            // menuDV
            // 
            this.menuDV.Name = "menuDV";

            this.menuDV.Size = new System.Drawing.Size(169, 22);

            this.menuDV.Text = "Thông tin Dịch vụ";
            this.menuDV.Click += new System.EventHandler(this.menuDV_Click);
            // 
            // menuQLNS
            // 
            this.menuQLNS.Name = "menuQLNS";
            this.menuQLNS.Size = new System.Drawing.Size(107, 20);
            this.menuQLNS.Text = "Quản lý Nhân sự";
            this.menuQLNS.Click += new System.EventHandler(this.menuQLNS_Click);
            // 
            // pnBack
            // 

            this.pnBack.Location = new System.Drawing.Point(0, 31);
            this.pnBack.Name = "pnBack";
            this.pnBack.Size = new System.Drawing.Size(1179, 536);

            this.pnBack.TabIndex = 5;
            // 
            // Exit
            // 
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(180, 22);
            this.Exit.Text = "Thoát chương trình";
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // frmBack
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize = new System.Drawing.Size(1179, 567);

            this.Controls.Add(this.pnBack);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmBack";
            this.Text = "QUẢN LÝ KHÁCH SẠN";
            this.Load += new System.EventHandler(this.frmBack_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuTrangchu;
        private System.Windows.Forms.ToolStripMenuItem menuQLKH;
        private System.Windows.Forms.ToolStripMenuItem menuDP;
        private System.Windows.Forms.ToolStripMenuItem menuDSKH;
        private System.Windows.Forms.ToolStripMenuItem menuQLHD;
        private System.Windows.Forms.ToolStripMenuItem menuQLDVP;
        private System.Windows.Forms.ToolStripMenuItem menuPhong;
        private System.Windows.Forms.ToolStripMenuItem menuDV;
        private System.Windows.Forms.ToolStripMenuItem menuQLNS;
        private System.Windows.Forms.Panel pnBack;
        private System.Windows.Forms.ToolStripMenuItem Exit;
    }
}