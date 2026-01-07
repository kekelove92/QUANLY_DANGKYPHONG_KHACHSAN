namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    partial class frmDatphong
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.startDate = new System.Windows.Forms.DateTimePicker();
            this.endDate = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtThanhtien = new System.Windows.Forms.TextBox();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.cbLoaiphong = new System.Windows.Forms.ComboBox();
            this.cbMaphong = new System.Windows.Forms.ComboBox();
            this.dgrDangky = new System.Windows.Forms.DataGridView();
            this.btnDatphong = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cbTrangthaidat = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnTaohoadon = new System.Windows.Forms.Button();
            this.cbDK_timkiem = new System.Windows.Forms.ComboBox();
            this.txtNhaptimkiem = new System.Windows.Forms.TextBox();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.txtMadk = new System.Windows.Forms.TextBox();
            this.txtDongia = new System.Windows.Forms.TextBox();
            this.btnTraphong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgrDangky)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "ĐẶT PHÒNG";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 54);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Thời gian thuê dự kiến";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(436, 54);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Loại phòng";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(669, 54);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mã phòng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(921, 54);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Đơn giá thuê";
            // 
            // startDate
            // 
            this.startDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.startDate.Location = new System.Drawing.Point(37, 87);
            this.startDate.Margin = new System.Windows.Forms.Padding(4);
            this.startDate.Name = "startDate";
            this.startDate.Size = new System.Drawing.Size(151, 22);
            this.startDate.TabIndex = 5;
            this.startDate.Value = new System.DateTime(2025, 9, 16, 16, 23, 2, 0);
            this.startDate.ValueChanged += new System.EventHandler(this.startDate_ValueChanged);
            // 
            // endDate
            // 
            this.endDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.endDate.Location = new System.Drawing.Point(224, 87);
            this.endDate.Margin = new System.Windows.Forms.Padding(4);
            this.endDate.Name = "endDate";
            this.endDate.Size = new System.Drawing.Size(151, 22);
            this.endDate.TabIndex = 6;
            this.endDate.Value = new System.DateTime(2025, 9, 16, 16, 23, 2, 0);
            this.endDate.ValueChanged += new System.EventHandler(this.endDate_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 158);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 16);
            this.label6.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(41, 132);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "Thành tiền";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(221, 132);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 16);
            this.label8.TabIndex = 9;
            this.label8.Text = "CCCD";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(437, 132);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(64, 16);
            this.label9.TabIndex = 10;
            this.label9.Text = "Họ và tên";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(669, 132);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 16);
            this.label10.TabIndex = 11;
            this.label10.Text = "Số điện thoại";
            // 
            // txtThanhtien
            // 
            this.txtThanhtien.Enabled = false;
            this.txtThanhtien.Location = new System.Drawing.Point(39, 159);
            this.txtThanhtien.Margin = new System.Windows.Forms.Padding(4);
            this.txtThanhtien.Name = "txtThanhtien";
            this.txtThanhtien.Size = new System.Drawing.Size(149, 22);
            this.txtThanhtien.TabIndex = 13;
            // 
            // txtCCCD
            // 
            this.txtCCCD.Location = new System.Drawing.Point(224, 159);
            this.txtCCCD.Margin = new System.Windows.Forms.Padding(4);
            this.txtCCCD.Name = "txtCCCD";
            this.txtCCCD.Size = new System.Drawing.Size(168, 22);
            this.txtCCCD.TabIndex = 14;
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(439, 159);
            this.txtHoten.Margin = new System.Windows.Forms.Padding(4);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.Size = new System.Drawing.Size(169, 22);
            this.txtHoten.TabIndex = 15;
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(672, 159);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(4);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(169, 22);
            this.txtSDT.TabIndex = 16;
            // 
            // cbLoaiphong
            // 
            this.cbLoaiphong.FormattingEnabled = true;
            this.cbLoaiphong.Location = new System.Drawing.Point(440, 86);
            this.cbLoaiphong.Margin = new System.Windows.Forms.Padding(4);
            this.cbLoaiphong.Name = "cbLoaiphong";
            this.cbLoaiphong.Size = new System.Drawing.Size(168, 24);
            this.cbLoaiphong.TabIndex = 18;
            this.cbLoaiphong.SelectedIndexChanged += new System.EventHandler(this.cbLoaiphong_SelectedIndexChanged);
            // 
            // cbMaphong
            // 
            this.cbMaphong.FormattingEnabled = true;
            this.cbMaphong.Location = new System.Drawing.Point(673, 87);
            this.cbMaphong.Margin = new System.Windows.Forms.Padding(4);
            this.cbMaphong.Name = "cbMaphong";
            this.cbMaphong.Size = new System.Drawing.Size(169, 24);
            this.cbMaphong.TabIndex = 19;
            this.cbMaphong.SelectedIndexChanged += new System.EventHandler(this.cbMaphong_SelectedIndexChanged);
            // 
            // dgrDangky
            // 
            this.dgrDangky.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrDangky.Location = new System.Drawing.Point(37, 289);
            this.dgrDangky.Margin = new System.Windows.Forms.Padding(4);
            this.dgrDangky.Name = "dgrDangky";
            this.dgrDangky.RowHeadersWidth = 51;
            this.dgrDangky.Size = new System.Drawing.Size(807, 263);
            this.dgrDangky.TabIndex = 20;
            this.dgrDangky.Click += new System.EventHandler(this.dgrDangky_Click);
            // 
            // btnDatphong
            // 
            this.btnDatphong.Location = new System.Drawing.Point(924, 289);
            this.btnDatphong.Margin = new System.Windows.Forms.Padding(4);
            this.btnDatphong.Name = "btnDatphong";
            this.btnDatphong.Size = new System.Drawing.Size(131, 38);
            this.btnDatphong.TabIndex = 21;
            this.btnDatphong.Text = "Đặt phòng";
            this.btnDatphong.UseVisualStyleBackColor = true;
            this.btnDatphong.Click += new System.EventHandler(this.btnDatphong_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(922, 349);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(131, 38);
            this.btnSua.TabIndex = 22;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(924, 403);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(131, 38);
            this.btnXoa.TabIndex = 23;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(33, 219);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(168, 16);
            this.label11.TabIndex = 24;
            this.label11.Text = "DANH SÁCH ĐẶT PHÒNG";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(197, 91);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(16, 16);
            this.label12.TabIndex = 25;
            this.label12.Text = "~";
            // 
            // cbTrangthaidat
            // 
            this.cbTrangthaidat.FormattingEnabled = true;
            this.cbTrangthaidat.Location = new System.Drawing.Point(925, 158);
            this.cbTrangthaidat.Margin = new System.Windows.Forms.Padding(4);
            this.cbTrangthaidat.Name = "cbTrangthaidat";
            this.cbTrangthaidat.Size = new System.Drawing.Size(169, 24);
            this.cbTrangthaidat.TabIndex = 26;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(923, 132);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(130, 16);
            this.label13.TabIndex = 27;
            this.label13.Text = "Trạng thái đặt phòng";
            // 
            // btnTaohoadon
            // 
            this.btnTaohoadon.Location = new System.Drawing.Point(924, 458);
            this.btnTaohoadon.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaohoadon.Name = "btnTaohoadon";
            this.btnTaohoadon.Size = new System.Drawing.Size(131, 38);
            this.btnTaohoadon.TabIndex = 28;
            this.btnTaohoadon.Text = "Tạo hóa đơn";
            this.btnTaohoadon.UseVisualStyleBackColor = true;
            this.btnTaohoadon.Click += new System.EventHandler(this.btnTaohoadon_Click);
            // 
            // cbDK_timkiem
            // 
            this.cbDK_timkiem.FormattingEnabled = true;
            this.cbDK_timkiem.Location = new System.Drawing.Point(37, 249);
            this.cbDK_timkiem.Margin = new System.Windows.Forms.Padding(4);
            this.cbDK_timkiem.Name = "cbDK_timkiem";
            this.cbDK_timkiem.Size = new System.Drawing.Size(169, 24);
            this.cbDK_timkiem.TabIndex = 29;
            // 
            // txtNhaptimkiem
            // 
            this.txtNhaptimkiem.Location = new System.Drawing.Point(229, 249);
            this.txtNhaptimkiem.Margin = new System.Windows.Forms.Padding(4);
            this.txtNhaptimkiem.Name = "txtNhaptimkiem";
            this.txtNhaptimkiem.Size = new System.Drawing.Size(323, 22);
            this.txtNhaptimkiem.TabIndex = 30;
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.Location = new System.Drawing.Point(573, 241);
            this.btnTimkiem.Margin = new System.Windows.Forms.Padding(4);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(131, 38);
            this.btnTimkiem.TabIndex = 31;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.UseVisualStyleBackColor = true;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(712, 241);
            this.btnReload.Margin = new System.Windows.Forms.Padding(4);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(131, 38);
            this.btnReload.TabIndex = 32;
            this.btnReload.Text = "Reload";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // txtMadk
            // 
            this.txtMadk.Enabled = false;
            this.txtMadk.Location = new System.Drawing.Point(926, 216);
            this.txtMadk.Margin = new System.Windows.Forms.Padding(4);
            this.txtMadk.Name = "txtMadk";
            this.txtMadk.Size = new System.Drawing.Size(169, 22);
            this.txtMadk.TabIndex = 33;
            this.txtMadk.Visible = false;
            // 
            // txtDongia
            // 
            this.txtDongia.Enabled = false;
            this.txtDongia.Location = new System.Drawing.Point(924, 85);
            this.txtDongia.Margin = new System.Windows.Forms.Padding(4);
            this.txtDongia.Name = "txtDongia";
            this.txtDongia.Size = new System.Drawing.Size(169, 22);
            this.txtDongia.TabIndex = 34;
            this.txtDongia.TextChanged += new System.EventHandler(this.txtDongia_TextChanged);
            // 
            // btnTraphong
            // 
            this.btnTraphong.Location = new System.Drawing.Point(924, 512);
            this.btnTraphong.Margin = new System.Windows.Forms.Padding(4);
            this.btnTraphong.Name = "btnTraphong";
            this.btnTraphong.Size = new System.Drawing.Size(131, 38);
            this.btnTraphong.TabIndex = 35;
            this.btnTraphong.Text = "Trả phòng";
            this.btnTraphong.UseVisualStyleBackColor = true;
            this.btnTraphong.Click += new System.EventHandler(this.btnTraphong_Click);
            // 
            // frmDatphong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 567);
            this.Controls.Add(this.btnTraphong);
            this.Controls.Add(this.txtDongia);
            this.Controls.Add(this.txtMadk);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnTimkiem);
            this.Controls.Add(this.txtNhaptimkiem);
            this.Controls.Add(this.cbDK_timkiem);
            this.Controls.Add(this.btnTaohoadon);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.cbTrangthaidat);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnDatphong);
            this.Controls.Add(this.dgrDangky);
            this.Controls.Add(this.cbMaphong);
            this.Controls.Add(this.cbLoaiphong);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.txtCCCD);
            this.Controls.Add(this.txtThanhtien);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.endDate);
            this.Controls.Add(this.startDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmDatphong";
            this.Text = "Đặt phòng";
            this.Load += new System.EventHandler(this.frmDatphong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgrDangky)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker startDate;
        private System.Windows.Forms.DateTimePicker endDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtThanhtien;
        private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.ComboBox cbLoaiphong;
        private System.Windows.Forms.ComboBox cbMaphong;
        private System.Windows.Forms.DataGridView dgrDangky;
        private System.Windows.Forms.Button btnDatphong;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbTrangthaidat;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnTaohoadon;
        private System.Windows.Forms.ComboBox cbDK_timkiem;
        private System.Windows.Forms.TextBox txtNhaptimkiem;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.TextBox txtMadk;
        private System.Windows.Forms.TextBox txtDongia;
        private System.Windows.Forms.Button btnTraphong;
    }
}