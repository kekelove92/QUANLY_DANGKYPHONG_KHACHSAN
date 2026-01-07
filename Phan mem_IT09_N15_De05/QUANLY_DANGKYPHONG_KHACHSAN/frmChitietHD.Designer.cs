namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    partial class frmChitietHD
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
            this.dgrChitietHD = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMaHD = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.txtSoluong = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtThanhtien = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpNgaysd = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnXuatHD = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.cbLoaiDV = new System.Windows.Forms.ComboBox();
            this.txtTongHD = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbTenDV = new System.Windows.Forms.ComboBox();
            this.txtMaCTHD = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgrChitietHD)).BeginInit();
            this.SuspendLayout();
            // 
            // dgrChitietHD
            // 
            this.dgrChitietHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrChitietHD.Location = new System.Drawing.Point(44, 87);
            this.dgrChitietHD.Name = "dgrChitietHD";
            this.dgrChitietHD.RowHeadersWidth = 51;
            this.dgrChitietHD.RowTemplate.Height = 24;
            this.dgrChitietHD.Size = new System.Drawing.Size(368, 439);
            this.dgrChitietHD.TabIndex = 0;
            this.dgrChitietHD.Click += new System.EventHandler(this.dgrChitietHD_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "CHI TIẾT HÓA ĐƠN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(478, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Mã hóa đơn";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(717, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tên dịch vụ";
            // 
            // txtMaHD
            // 
            this.txtMaHD.Enabled = false;
            this.txtMaHD.Location = new System.Drawing.Point(481, 112);
            this.txtMaHD.Name = "txtMaHD";
            this.txtMaHD.Size = new System.Drawing.Size(176, 22);
            this.txtMaHD.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(478, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Đơn giá";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(717, 237);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Số lượng";
            // 
            // txtGia
            // 
            this.txtGia.Enabled = false;
            this.txtGia.Location = new System.Drawing.Point(481, 270);
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(176, 22);
            this.txtGia.TabIndex = 8;
            // 
            // txtSoluong
            // 
            this.txtSoluong.Location = new System.Drawing.Point(720, 270);
            this.txtSoluong.Name = "txtSoluong";
            this.txtSoluong.Size = new System.Drawing.Size(176, 22);
            this.txtSoluong.TabIndex = 9;
            this.txtSoluong.TextChanged += new System.EventHandler(this.txtSoluong_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(478, 334);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "Thành tiền";
            // 
            // txtThanhtien
            // 
            this.txtThanhtien.Enabled = false;
            this.txtThanhtien.Location = new System.Drawing.Point(481, 381);
            this.txtThanhtien.Name = "txtThanhtien";
            this.txtThanhtien.Size = new System.Drawing.Size(176, 22);
            this.txtThanhtien.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(717, 334);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "Ngày sử dụng";
            // 
            // dtpNgaysd
            // 
            this.dtpNgaysd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaysd.Location = new System.Drawing.Point(720, 379);
            this.dtpNgaysd.Name = "dtpNgaysd";
            this.dtpNgaysd.Size = new System.Drawing.Size(176, 22);
            this.dtpNgaysd.TabIndex = 13;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(974, 103);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 41);
            this.button1.TabIndex = 14;
            this.button1.Text = "Thêm mới";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(974, 174);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(141, 41);
            this.button2.TabIndex = 15;
            this.button2.Text = "Sửa";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(974, 251);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(141, 41);
            this.button3.TabIndex = 16;
            this.button3.Text = "Xóa";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnXuatHD
            // 
            this.btnXuatHD.Location = new System.Drawing.Point(974, 322);
            this.btnXuatHD.Name = "btnXuatHD";
            this.btnXuatHD.Size = new System.Drawing.Size(141, 41);
            this.btnXuatHD.TabIndex = 17;
            this.btnXuatHD.Text = "In hóa đơn";
            this.btnXuatHD.UseVisualStyleBackColor = true;
            this.btnXuatHD.Click += new System.EventHandler(this.btnXuatHD_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(480, 152);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 16);
            this.label8.TabIndex = 19;
            this.label8.Text = "Loại dịch vụ";
            // 
            // cbLoaiDV
            // 
            this.cbLoaiDV.FormattingEnabled = true;
            this.cbLoaiDV.Location = new System.Drawing.Point(483, 190);
            this.cbLoaiDV.Name = "cbLoaiDV";
            this.cbLoaiDV.Size = new System.Drawing.Size(174, 24);
            this.cbLoaiDV.TabIndex = 20;
            this.cbLoaiDV.SelectedIndexChanged += new System.EventHandler(this.cbLoaiDV_SelectedIndexChanged);
            // 
            // txtTongHD
            // 
            this.txtTongHD.Enabled = false;
            this.txtTongHD.Location = new System.Drawing.Point(720, 112);
            this.txtTongHD.Name = "txtTongHD";
            this.txtTongHD.Size = new System.Drawing.Size(176, 22);
            this.txtTongHD.TabIndex = 21;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(717, 84);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 16);
            this.label9.TabIndex = 22;
            this.label9.Text = "Tổng hóa đơn";
            // 
            // cbTenDV
            // 
            this.cbTenDV.FormattingEnabled = true;
            this.cbTenDV.Location = new System.Drawing.Point(720, 190);
            this.cbTenDV.Name = "cbTenDV";
            this.cbTenDV.Size = new System.Drawing.Size(174, 24);
            this.cbTenDV.TabIndex = 23;
            this.cbTenDV.SelectedIndexChanged += new System.EventHandler(this.cbTenDV_SelectedIndexChanged);
            // 
            // txtMaCTHD
            // 
            this.txtMaCTHD.Enabled = false;
            this.txtMaCTHD.Location = new System.Drawing.Point(481, 463);
            this.txtMaCTHD.Name = "txtMaCTHD";
            this.txtMaCTHD.Size = new System.Drawing.Size(415, 22);
            this.txtMaCTHD.TabIndex = 24;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(480, 432);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(118, 16);
            this.label10.TabIndex = 25;
            this.label10.Text = "Mã chi tiết hóa đơn";
            // 
            // frmChitietHD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 567);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtMaCTHD);
            this.Controls.Add(this.cbTenDV);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtTongHD);
            this.Controls.Add(this.cbLoaiDV);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnXuatHD);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dtpNgaysd);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtThanhtien);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtSoluong);
            this.Controls.Add(this.txtGia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaHD);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgrChitietHD);
            this.Name = "frmChitietHD";
            this.Text = "Chi tiết Hóa đơn";
            this.Load += new System.EventHandler(this.frmChitietHD_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgrChitietHD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgrChitietHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.TextBox txtSoluong;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtThanhtien;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpNgaysd;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnXuatHD;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbLoaiDV;
        private System.Windows.Forms.TextBox txtTongHD;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbTenDV;
        private System.Windows.Forms.TextBox txtMaCTHD;
        private System.Windows.Forms.Label label10;
    }
}