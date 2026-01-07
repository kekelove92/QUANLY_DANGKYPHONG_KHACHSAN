namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    partial class frmPhong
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
            this.dgrPhong = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMaphong = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.rbTrungbinh = new System.Windows.Forms.RadioButton();
            this.rbCaocap = new System.Windows.Forms.RadioButton();
            this.rbTongthong = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtSolan = new System.Windows.Forms.TextBox();
            this.txtDoanhthu = new System.Windows.Forms.TextBox();
            this.txtGiathue = new System.Windows.Forms.TextBox();
            this.cbLoaiphong = new System.Windows.Forms.ComboBox();
            this.cbTang = new System.Windows.Forms.ComboBox();
            this.cbTrangthai = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.txtNhaptimkiem = new System.Windows.Forms.TextBox();
            this.cbDK_timkiem = new System.Windows.Forms.ComboBox();
            this.txtTenphong = new System.Windows.Forms.TextBox();
            this.btnReload = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgrPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "DANH SÁCH PHÒNG";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 268);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "THÔNG TIN PHÒNG";
            // 
            // dgrPhong
            // 
            this.dgrPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrPhong.Location = new System.Drawing.Point(29, 101);
            this.dgrPhong.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgrPhong.Name = "dgrPhong";
            this.dgrPhong.RowHeadersWidth = 51;
            this.dgrPhong.RowTemplate.Height = 24;
            this.dgrPhong.Size = new System.Drawing.Size(712, 142);
            this.dgrPhong.TabIndex = 2;
            this.dgrPhong.Click += new System.EventHandler(this.dgrPhong_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(31, 302);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Mã phòng";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(156, 302);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Loại phòng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(268, 302);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Tầng";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(387, 302);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Tên phòng";
            // 
            // txtMaphong
            // 
            this.txtMaphong.Enabled = false;
            this.txtMaphong.Location = new System.Drawing.Point(33, 327);
            this.txtMaphong.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMaphong.Name = "txtMaphong";
            this.txtMaphong.Size = new System.Drawing.Size(103, 20);
            this.txtMaphong.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(635, 302);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "Trạng thái phòng";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 374);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "Cơ sở vật chất";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(513, 302);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Giá thuê";
            // 
            // rbTrungbinh
            // 
            this.rbTrungbinh.AutoSize = true;
            this.rbTrungbinh.Location = new System.Drawing.Point(33, 400);
            this.rbTrungbinh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbTrungbinh.Name = "rbTrungbinh";
            this.rbTrungbinh.Size = new System.Drawing.Size(76, 17);
            this.rbTrungbinh.TabIndex = 11;
            this.rbTrungbinh.TabStop = true;
            this.rbTrungbinh.Text = "Trung bình";
            this.rbTrungbinh.UseVisualStyleBackColor = true;
            // 
            // rbCaocap
            // 
            this.rbCaocap.AutoSize = true;
            this.rbCaocap.Location = new System.Drawing.Point(159, 400);
            this.rbCaocap.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbCaocap.Name = "rbCaocap";
            this.rbCaocap.Size = new System.Drawing.Size(65, 17);
            this.rbCaocap.TabIndex = 12;
            this.rbCaocap.TabStop = true;
            this.rbCaocap.Text = "Cao cấp";
            this.rbCaocap.UseVisualStyleBackColor = true;
            // 
            // rbTongthong
            // 
            this.rbTongthong.AutoSize = true;
            this.rbTongthong.Location = new System.Drawing.Point(270, 400);
            this.rbTongthong.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbTongthong.Name = "rbTongthong";
            this.rbTongthong.Size = new System.Drawing.Size(80, 17);
            this.rbTongthong.TabIndex = 13;
            this.rbTongthong.TabStop = true;
            this.rbTongthong.Text = "Tổng thống";
            this.rbTongthong.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(387, 374);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(87, 13);
            this.label10.TabIndex = 14;
            this.label10.Text = "Tổng số lần thuê";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(513, 374);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(83, 13);
            this.label11.TabIndex = 15;
            this.label11.Text = "Tổng doanh thu";
            // 
            // txtSolan
            // 
            this.txtSolan.Enabled = false;
            this.txtSolan.Location = new System.Drawing.Point(389, 398);
            this.txtSolan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSolan.Name = "txtSolan";
            this.txtSolan.Size = new System.Drawing.Size(103, 20);
            this.txtSolan.TabIndex = 16;
            // 
            // txtDoanhthu
            // 
            this.txtDoanhthu.Enabled = false;
            this.txtDoanhthu.Location = new System.Drawing.Point(515, 398);
            this.txtDoanhthu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDoanhthu.Name = "txtDoanhthu";
            this.txtDoanhthu.Size = new System.Drawing.Size(103, 20);
            this.txtDoanhthu.TabIndex = 17;
            // 
            // txtGiathue
            // 
            this.txtGiathue.Location = new System.Drawing.Point(515, 327);
            this.txtGiathue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtGiathue.Name = "txtGiathue";
            this.txtGiathue.Size = new System.Drawing.Size(103, 20);
            this.txtGiathue.TabIndex = 18;
            // 
            // cbLoaiphong
            // 
            this.cbLoaiphong.FormattingEnabled = true;
            this.cbLoaiphong.Location = new System.Drawing.Point(159, 327);
            this.cbLoaiphong.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbLoaiphong.Name = "cbLoaiphong";
            this.cbLoaiphong.Size = new System.Drawing.Size(92, 21);
            this.cbLoaiphong.TabIndex = 19;
            // 
            // cbTang
            // 
            this.cbTang.FormattingEnabled = true;
            this.cbTang.Location = new System.Drawing.Point(270, 327);
            this.cbTang.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbTang.Name = "cbTang";
            this.cbTang.Size = new System.Drawing.Size(92, 21);
            this.cbTang.TabIndex = 20;
            // 
            // cbTrangthai
            // 
            this.cbTrangthai.FormattingEnabled = true;
            this.cbTrangthai.Location = new System.Drawing.Point(637, 325);
            this.cbTrangthai.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbTrangthai.Name = "cbTrangthai";
            this.cbTrangthai.Size = new System.Drawing.Size(106, 21);
            this.cbTrangthai.TabIndex = 22;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(773, 101);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(83, 27);
            this.btnThem.TabIndex = 23;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(773, 156);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(83, 27);
            this.btnSua.TabIndex = 24;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(773, 216);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(83, 27);
            this.btnXoa.TabIndex = 25;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.Location = new System.Drawing.Point(540, 60);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(98, 31);
            this.btnTimkiem.TabIndex = 44;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.UseVisualStyleBackColor = true;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // txtNhaptimkiem
            // 
            this.txtNhaptimkiem.Location = new System.Drawing.Point(170, 67);
            this.txtNhaptimkiem.Name = "txtNhaptimkiem";
            this.txtNhaptimkiem.Size = new System.Drawing.Size(354, 20);
            this.txtNhaptimkiem.TabIndex = 43;
            // 
            // cbDK_timkiem
            // 
            this.cbDK_timkiem.FormattingEnabled = true;
            this.cbDK_timkiem.Location = new System.Drawing.Point(30, 67);
            this.cbDK_timkiem.Name = "cbDK_timkiem";
            this.cbDK_timkiem.Size = new System.Drawing.Size(128, 21);
            this.cbDK_timkiem.TabIndex = 42;
            // 
            // txtTenphong
            // 
            this.txtTenphong.Location = new System.Drawing.Point(389, 328);
            this.txtTenphong.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTenphong.Name = "txtTenphong";
            this.txtTenphong.Size = new System.Drawing.Size(103, 20);
            this.txtTenphong.TabIndex = 45;
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(644, 60);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(98, 31);
            this.btnReload.TabIndex = 46;
            this.btnReload.Text = "Reload";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // frmPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.txtTenphong);
            this.Controls.Add(this.btnTimkiem);
            this.Controls.Add(this.txtNhaptimkiem);
            this.Controls.Add(this.cbDK_timkiem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.cbTrangthai);
            this.Controls.Add(this.cbTang);
            this.Controls.Add(this.cbLoaiphong);
            this.Controls.Add(this.txtGiathue);
            this.Controls.Add(this.txtDoanhthu);
            this.Controls.Add(this.txtSolan);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.rbTongthong);
            this.Controls.Add(this.rbCaocap);
            this.Controls.Add(this.rbTrungbinh);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtMaphong);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgrPhong);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmPhong";
            this.Text = "Thông tin Phòng";
            this.Load += new System.EventHandler(this.frmPhong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgrPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgrPhong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMaphong;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton rbTrungbinh;
        private System.Windows.Forms.RadioButton rbCaocap;
        private System.Windows.Forms.RadioButton rbTongthong;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtSolan;
        private System.Windows.Forms.TextBox txtDoanhthu;
        private System.Windows.Forms.TextBox txtGiathue;
        private System.Windows.Forms.ComboBox cbLoaiphong;
        private System.Windows.Forms.ComboBox cbTang;
        private System.Windows.Forms.ComboBox cbTrangthai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.TextBox txtNhaptimkiem;
        private System.Windows.Forms.ComboBox cbDK_timkiem;
        private System.Windows.Forms.TextBox txtTenphong;
        private System.Windows.Forms.Button btnReload;
    }
}