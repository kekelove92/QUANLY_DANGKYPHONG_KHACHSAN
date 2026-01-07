namespace QUANLY_DANGKYPHONG_KHACHSAN
{
    partial class frmDichvu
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
            this.dgrDichvu = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMaDv = new System.Windows.Forms.TextBox();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.txtTenDV = new System.Windows.Forms.TextBox();
            this.txtDoanhthu = new System.Windows.Forms.TextBox();
            this.txtSolan = new System.Windows.Forms.TextBox();
            this.cbLoaiDV = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnBaocaoDV = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.txtNhaptimkiem = new System.Windows.Forms.TextBox();
            this.cbTimkiem = new System.Windows.Forms.ComboBox();
            this.btnReload = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgrDichvu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgrDichvu
            // 
            this.dgrDichvu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrDichvu.Location = new System.Drawing.Point(35, 116);
            this.dgrDichvu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgrDichvu.Name = "dgrDichvu";
            this.dgrDichvu.RowHeadersWidth = 51;
            this.dgrDichvu.RowTemplate.Height = 24;
            this.dgrDichvu.Size = new System.Drawing.Size(819, 204);
            this.dgrDichvu.TabIndex = 0;
            this.dgrDichvu.Click += new System.EventHandler(this.dgrDichvu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "DANH SÁCH DỊCH VỤ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 361);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "THÔNG TIN DỊCH VỤ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 395);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Mã dịch vụ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(225, 395);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Loại dịch vụ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(421, 395);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "Tên dịch vụ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 485);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Giá thành";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(225, 485);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(128, 16);
            this.label7.TabIndex = 7;
            this.label7.Text = "Số lần được sử dụng";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(421, 485);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 16);
            this.label8.TabIndex = 8;
            this.label8.Text = "Tổng doanh thu";
            // 
            // txtMaDv
            // 
            this.txtMaDv.Enabled = false;
            this.txtMaDv.Location = new System.Drawing.Point(36, 430);
            this.txtMaDv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaDv.Name = "txtMaDv";
            this.txtMaDv.Size = new System.Drawing.Size(145, 22);
            this.txtMaDv.TabIndex = 9;
            // 
            // txtGia
            // 
            this.txtGia.Location = new System.Drawing.Point(36, 511);
            this.txtGia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(145, 22);
            this.txtGia.TabIndex = 10;
            // 
            // txtTenDV
            // 
            this.txtTenDV.Location = new System.Drawing.Point(424, 430);
            this.txtTenDV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTenDV.Name = "txtTenDV";
            this.txtTenDV.Size = new System.Drawing.Size(145, 22);
            this.txtTenDV.TabIndex = 11;
            // 
            // txtDoanhthu
            // 
            this.txtDoanhthu.Enabled = false;
            this.txtDoanhthu.Location = new System.Drawing.Point(424, 511);
            this.txtDoanhthu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDoanhthu.Name = "txtDoanhthu";
            this.txtDoanhthu.Size = new System.Drawing.Size(145, 22);
            this.txtDoanhthu.TabIndex = 12;
            // 
            // txtSolan
            // 
            this.txtSolan.Enabled = false;
            this.txtSolan.Location = new System.Drawing.Point(228, 511);
            this.txtSolan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSolan.Name = "txtSolan";
            this.txtSolan.Size = new System.Drawing.Size(145, 22);
            this.txtSolan.TabIndex = 13;
            // 
            // cbLoaiDV
            // 
            this.cbLoaiDV.FormattingEnabled = true;
            this.cbLoaiDV.Location = new System.Drawing.Point(228, 430);
            this.cbLoaiDV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbLoaiDV.Name = "cbLoaiDV";
            this.cbLoaiDV.Size = new System.Drawing.Size(145, 24);
            this.cbLoaiDV.TabIndex = 14;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(935, 79);
            this.btnThem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(131, 43);
            this.btnThem.TabIndex = 15;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(935, 156);
            this.btnSua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(131, 43);
            this.btnSua.TabIndex = 16;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(935, 239);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(131, 43);
            this.btnXoa.TabIndex = 17;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnBaocaoDV
            // 
            this.btnBaocaoDV.Location = new System.Drawing.Point(935, 332);
            this.btnBaocaoDV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBaocaoDV.Name = "btnBaocaoDV";
            this.btnBaocaoDV.Size = new System.Drawing.Size(131, 57);
            this.btnBaocaoDV.TabIndex = 18;
            this.btnBaocaoDV.Text = "Báo cáo xu hướng sử dụng dịch vụ";
            this.btnBaocaoDV.UseVisualStyleBackColor = true;
            this.btnBaocaoDV.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.Location = new System.Drawing.Point(583, 71);
            this.btnTimkiem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(131, 38);
            this.btnTimkiem.TabIndex = 34;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.UseVisualStyleBackColor = true;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // txtNhaptimkiem
            // 
            this.txtNhaptimkiem.Location = new System.Drawing.Point(202, 79);
            this.txtNhaptimkiem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNhaptimkiem.Name = "txtNhaptimkiem";
            this.txtNhaptimkiem.Size = new System.Drawing.Size(369, 22);
            this.txtNhaptimkiem.TabIndex = 33;
            // 
            // cbTimkiem
            // 
            this.cbTimkiem.FormattingEnabled = true;
            this.cbTimkiem.Location = new System.Drawing.Point(36, 79);
            this.cbTimkiem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbTimkiem.Name = "cbTimkiem";
            this.cbTimkiem.Size = new System.Drawing.Size(158, 24);
            this.cbTimkiem.TabIndex = 32;
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(722, 71);
            this.btnReload.Margin = new System.Windows.Forms.Padding(4);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(131, 38);
            this.btnReload.TabIndex = 35;
            this.btnReload.Text = "Reload";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // frmDichvu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 567);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnTimkiem);
            this.Controls.Add(this.txtNhaptimkiem);
            this.Controls.Add(this.cbTimkiem);
            this.Controls.Add(this.btnBaocaoDV);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.cbLoaiDV);
            this.Controls.Add(this.txtSolan);
            this.Controls.Add(this.txtDoanhthu);
            this.Controls.Add(this.txtTenDV);
            this.Controls.Add(this.txtGia);
            this.Controls.Add(this.txtMaDv);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgrDichvu);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmDichvu";
            this.Text = "Quản lý dịch vụ";
            this.Load += new System.EventHandler(this.frmDichvu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgrDichvu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgrDichvu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMaDv;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.TextBox txtTenDV;
        private System.Windows.Forms.TextBox txtDoanhthu;
        private System.Windows.Forms.TextBox txtSolan;
        private System.Windows.Forms.ComboBox cbLoaiDV;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnBaocaoDV;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.TextBox txtNhaptimkiem;
        private System.Windows.Forms.ComboBox cbTimkiem;
        private System.Windows.Forms.Button btnReload;
    }
}