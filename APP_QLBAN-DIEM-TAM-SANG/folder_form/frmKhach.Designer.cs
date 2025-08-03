namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	partial class frmKhach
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
			this.components = new System.ComponentModel.Container();
			this.txtTimten = new System.Windows.Forms.TextBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label2 = new System.Windows.Forms.Label();
			this.lbTimkiem = new System.Windows.Forms.Label();
			this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.btnIn = new System.Windows.Forms.Button();
			this.btnThem = new System.Windows.Forms.Button();
			this.btnSua = new System.Windows.Forms.Button();
			this.btnXoa = new System.Windows.Forms.Button();
			this.btnThoat = new System.Windows.Forms.Button();
			this.btnLammoi = new System.Windows.Forms.Button();
			this.btnInport = new System.Windows.Forms.Button();
			this.btnExport = new System.Windows.Forms.Button();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.dtpNgaysinh = new System.Windows.Forms.DateTimePicker();
			this.txtSdt = new System.Windows.Forms.TextBox();
			this.txtEmail = new System.Windows.Forms.TextBox();
			this.txtDiachi = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.txtTenkhach = new System.Windows.Forms.TextBox();
			this.label12 = new System.Windows.Forms.Label();
			this.txtMakhach = new System.Windows.Forms.TextBox();
			this.label13 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.btnTimkiem = new System.Windows.Forms.Button();
			this.radNam = new System.Windows.Forms.RadioButton();
			this.radNu = new System.Windows.Forms.RadioButton();
			this.radKhac = new System.Windows.Forms.RadioButton();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.SuspendLayout();
			// 
			// txtTimten
			// 
			this.txtTimten.Location = new System.Drawing.Point(171, 239);
			this.txtTimten.Name = "txtTimten";
			this.txtTimten.Size = new System.Drawing.Size(100, 20);
			this.txtTimten.TabIndex = 26;
			this.txtTimten.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimten_KeyDown);
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 348);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(807, 267);
			this.dataGridView1.TabIndex = 28;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick_1);
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.LightSalmon;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.DarkRed;
			this.label2.Location = new System.Drawing.Point(12, 8);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(800, 71);
			this.label2.TabIndex = 29;
			this.label2.Text = "Danh Mục Khách Hàng";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lbTimkiem
			// 
			this.lbTimkiem.ForeColor = System.Drawing.Color.IndianRed;
			this.lbTimkiem.Location = new System.Drawing.Point(246, 193);
			this.lbTimkiem.Name = "lbTimkiem";
			this.lbTimkiem.Size = new System.Drawing.Size(263, 23);
			this.lbTimkiem.TabIndex = 32;
			this.lbTimkiem.Text = "Chế độ tìm kiếm";
			this.lbTimkiem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// errorProvider1
			// 
			this.errorProvider1.ContainerControl = this;
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.btnIn);
			this.groupBox2.Controls.Add(this.btnThem);
			this.groupBox2.Controls.Add(this.btnSua);
			this.groupBox2.Controls.Add(this.btnXoa);
			this.groupBox2.Controls.Add(this.btnThoat);
			this.groupBox2.Controls.Add(this.btnLammoi);
			this.groupBox2.Controls.Add(this.btnInport);
			this.groupBox2.Controls.Add(this.btnExport);
			this.groupBox2.Location = new System.Drawing.Point(12, 285);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(807, 57);
			this.groupBox2.TabIndex = 31;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thao tác";
			// 
			// btnIn
			// 
			this.btnIn.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.checking;
			this.btnIn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnIn.Location = new System.Drawing.Point(436, 13);
			this.btnIn.Name = "btnIn";
			this.btnIn.Size = new System.Drawing.Size(75, 37);
			this.btnIn.TabIndex = 17;
			this.btnIn.Text = "In Ấn";
			this.btnIn.UseVisualStyleBackColor = true;
			this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
			// 
			// btnThem
			// 
			this.btnThem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnThem.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Add_icon;
			this.btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnThem.Location = new System.Drawing.Point(31, 13);
			this.btnThem.Name = "btnThem";
			this.btnThem.Size = new System.Drawing.Size(75, 37);
			this.btnThem.TabIndex = 12;
			this.btnThem.Text = "Thêm";
			this.btnThem.UseVisualStyleBackColor = true;
			this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
			// 
			// btnSua
			// 
			this.btnSua.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.edit__1_;
			this.btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnSua.Location = new System.Drawing.Point(112, 13);
			this.btnSua.Name = "btnSua";
			this.btnSua.Size = new System.Drawing.Size(75, 37);
			this.btnSua.TabIndex = 13;
			this.btnSua.Text = "Sửa";
			this.btnSua.UseVisualStyleBackColor = true;
			this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
			// 
			// btnXoa
			// 
			this.btnXoa.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Button_Delete_icon;
			this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnXoa.Location = new System.Drawing.Point(193, 13);
			this.btnXoa.Name = "btnXoa";
			this.btnXoa.Size = new System.Drawing.Size(75, 37);
			this.btnXoa.TabIndex = 14;
			this.btnXoa.Text = "Xóa";
			this.btnXoa.UseVisualStyleBackColor = true;
			this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
			// 
			// btnThoat
			// 
			this.btnThoat.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.close;
			this.btnThoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnThoat.Location = new System.Drawing.Point(355, 13);
			this.btnThoat.Name = "btnThoat";
			this.btnThoat.Size = new System.Drawing.Size(75, 37);
			this.btnThoat.TabIndex = 15;
			this.btnThoat.Text = "Thoát";
			this.btnThoat.UseVisualStyleBackColor = true;
			this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
			// 
			// btnLammoi
			// 
			this.btnLammoi.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Button_Refresh_icon;
			this.btnLammoi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnLammoi.Location = new System.Drawing.Point(274, 13);
			this.btnLammoi.Name = "btnLammoi";
			this.btnLammoi.Size = new System.Drawing.Size(75, 37);
			this.btnLammoi.TabIndex = 16;
			this.btnLammoi.Text = "Làm mới";
			this.btnLammoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnLammoi.UseVisualStyleBackColor = true;
			this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
			// 
			// btnInport
			// 
			this.btnInport.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.import;
			this.btnInport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnInport.Location = new System.Drawing.Point(612, 12);
			this.btnInport.Name = "btnInport";
			this.btnInport.Size = new System.Drawing.Size(89, 38);
			this.btnInport.TabIndex = 10;
			this.btnInport.Text = "Import Excel";
			this.btnInport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnInport.UseVisualStyleBackColor = true;
			this.btnInport.Click += new System.EventHandler(this.btnInport_Click);
			// 
			// btnExport
			// 
			this.btnExport.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.export;
			this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnExport.Location = new System.Drawing.Point(517, 13);
			this.btnExport.Name = "btnExport";
			this.btnExport.Size = new System.Drawing.Size(89, 37);
			this.btnExport.TabIndex = 11;
			this.btnExport.Text = "Export Excel";
			this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnExport.UseVisualStyleBackColor = true;
			this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.radKhac);
			this.groupBox3.Controls.Add(this.radNu);
			this.groupBox3.Controls.Add(this.radNam);
			this.groupBox3.Controls.Add(this.dtpNgaysinh);
			this.groupBox3.Controls.Add(this.txtSdt);
			this.groupBox3.Controls.Add(this.txtEmail);
			this.groupBox3.Controls.Add(this.txtDiachi);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.label6);
			this.groupBox3.Controls.Add(this.label10);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.txtTenkhach);
			this.groupBox3.Controls.Add(this.label12);
			this.groupBox3.Controls.Add(this.txtMakhach);
			this.groupBox3.Controls.Add(this.label13);
			this.groupBox3.Location = new System.Drawing.Point(12, 82);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(800, 108);
			this.groupBox3.TabIndex = 33;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Thông tin chi tiết về Khách Hàng";
			// 
			// dtpNgaysinh
			// 
			this.dtpNgaysinh.CustomFormat = "MM/dd/yyyy";
			this.dtpNgaysinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaysinh.Location = new System.Drawing.Point(286, 22);
			this.dtpNgaysinh.Name = "dtpNgaysinh";
			this.dtpNgaysinh.Size = new System.Drawing.Size(100, 20);
			this.dtpNgaysinh.TabIndex = 4;
			// 
			// txtSdt
			// 
			this.txtSdt.Location = new System.Drawing.Point(517, 45);
			this.txtSdt.Name = "txtSdt";
			this.txtSdt.Size = new System.Drawing.Size(100, 20);
			this.txtSdt.TabIndex = 2;
			// 
			// txtEmail
			// 
			this.txtEmail.Location = new System.Drawing.Point(679, 22);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new System.Drawing.Size(100, 20);
			this.txtEmail.TabIndex = 2;
			// 
			// txtDiachi
			// 
			this.txtDiachi.Location = new System.Drawing.Point(517, 19);
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.Size = new System.Drawing.Size(100, 20);
			this.txtDiachi.TabIndex = 2;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(641, 28);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(32, 13);
			this.label4.TabIndex = 3;
			this.label4.Text = "Email";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(456, 25);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(40, 13);
			this.label5.TabIndex = 3;
			this.label5.Text = "Địa chỉ";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(220, 26);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(54, 13);
			this.label6.TabIndex = 3;
			this.label6.Text = "Ngày sinh";
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(441, 51);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(70, 13);
			this.label10.TabIndex = 3;
			this.label10.Text = "Số điện thoại";
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(219, 51);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(47, 13);
			this.label11.TabIndex = 3;
			this.label11.Text = "Giới tính";
			// 
			// txtTenkhach
			// 
			this.txtTenkhach.Location = new System.Drawing.Point(90, 45);
			this.txtTenkhach.Name = "txtTenkhach";
			this.txtTenkhach.Size = new System.Drawing.Size(100, 20);
			this.txtTenkhach.TabIndex = 2;
			// 
			// label12
			// 
			this.label12.AutoSize = true;
			this.label12.Location = new System.Drawing.Point(2, 52);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(86, 13);
			this.label12.TabIndex = 3;
			this.label12.Text = "Tên khách hàng";
			// 
			// txtMakhach
			// 
			this.txtMakhach.Location = new System.Drawing.Point(90, 19);
			this.txtMakhach.Name = "txtMakhach";
			this.txtMakhach.Size = new System.Drawing.Size(100, 20);
			this.txtMakhach.TabIndex = 2;
			// 
			// label13
			// 
			this.label13.AutoSize = true;
			this.label13.Location = new System.Drawing.Point(2, 25);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(82, 13);
			this.label13.TabIndex = 3;
			this.label13.Text = "Mã khách hàng";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(15, 241);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(126, 13);
			this.label1.TabIndex = 34;
			this.label1.Text = "Tìm theo tên khách hàng";
			// 
			// btnTimkiem
			// 
			this.btnTimkiem.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Zoom_icon;
			this.btnTimkiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnTimkiem.Location = new System.Drawing.Point(308, 232);
			this.btnTimkiem.Name = "btnTimkiem";
			this.btnTimkiem.Size = new System.Drawing.Size(75, 27);
			this.btnTimkiem.TabIndex = 35;
			this.btnTimkiem.Text = "Tìm kiếm";
			this.btnTimkiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnTimkiem.UseVisualStyleBackColor = true;
			this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
			// 
			// radNam
			// 
			this.radNam.AutoSize = true;
			this.radNam.Location = new System.Drawing.Point(272, 50);
			this.radNam.Name = "radNam";
			this.radNam.Size = new System.Drawing.Size(47, 17);
			this.radNam.TabIndex = 5;
			this.radNam.TabStop = true;
			this.radNam.Text = "Nam";
			this.radNam.UseVisualStyleBackColor = true;
			this.radNam.CheckedChanged += new System.EventHandler(this.radNam_CheckedChanged);
			// 
			// radNu
			// 
			this.radNu.AutoSize = true;
			this.radNu.Location = new System.Drawing.Point(325, 50);
			this.radNu.Name = "radNu";
			this.radNu.Size = new System.Drawing.Size(39, 17);
			this.radNu.TabIndex = 6;
			this.radNu.TabStop = true;
			this.radNu.Text = "Nữ";
			this.radNu.UseVisualStyleBackColor = true;
			this.radNu.CheckedChanged += new System.EventHandler(this.radNu_CheckedChanged);
			// 
			// radKhac
			// 
			this.radKhac.AutoSize = true;
			this.radKhac.Location = new System.Drawing.Point(370, 50);
			this.radKhac.Name = "radKhac";
			this.radKhac.Size = new System.Drawing.Size(50, 17);
			this.radKhac.TabIndex = 7;
			this.radKhac.TabStop = true;
			this.radKhac.Text = "Khác";
			this.radKhac.UseVisualStyleBackColor = true;
			this.radKhac.CheckedChanged += new System.EventHandler(this.radKhac_CheckedChanged);
			// 
			// frmKhach
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(837, 644);
			this.Controls.Add(this.btnTimkiem);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.txtTimten);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lbTimkiem);
			this.Controls.Add(this.groupBox2);
			this.Name = "frmKhach";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Khách hàng";
			this.Load += new System.EventHandler(this.frmKhach_Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.TextBox txtTimten;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lbTimkiem;
		private System.Windows.Forms.ErrorProvider errorProvider1;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.GroupBox groupBox3;
		private System.Windows.Forms.DateTimePicker dtpNgaysinh;
		private System.Windows.Forms.TextBox txtSdt;
		private System.Windows.Forms.TextBox txtEmail;
		private System.Windows.Forms.TextBox txtDiachi;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.TextBox txtTenkhach;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.TextBox txtMakhach;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnIn;
		private System.Windows.Forms.Button btnThem;
		private System.Windows.Forms.Button btnSua;
		private System.Windows.Forms.Button btnXoa;
		private System.Windows.Forms.Button btnThoat;
		private System.Windows.Forms.Button btnLammoi;
		private System.Windows.Forms.Button btnInport;
		private System.Windows.Forms.Button btnExport;
		private System.Windows.Forms.Button btnTimkiem;
		private System.Windows.Forms.RadioButton radKhac;
		private System.Windows.Forms.RadioButton radNu;
		private System.Windows.Forms.RadioButton radNam;
	}
}