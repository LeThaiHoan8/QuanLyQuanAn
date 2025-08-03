namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	partial class frmHoaDon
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
			this.btnTimkiem = new System.Windows.Forms.Button();
			this.btnIn = new System.Windows.Forms.Button();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.btnXoa = new System.Windows.Forms.Button();
			this.btnThoat = new System.Windows.Forms.Button();
			this.btnLammoi = new System.Windows.Forms.Button();
			this.btnExport = new System.Windows.Forms.Button();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbBan = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.txtTrangthai = new System.Windows.Forms.TextBox();
			this.cmbNhanVien = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.dtpNgay = new System.Windows.Forms.DateTimePicker();
			this.txtMaHD = new System.Windows.Forms.TextBox();
			this.label13 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.txtTongtien = new System.Windows.Forms.TextBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label2 = new System.Windows.Forms.Label();
			this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
			this.chkTimTen = new System.Windows.Forms.CheckBox();
			this.chkTimTrangThai = new System.Windows.Forms.CheckBox();
			this.dtpNgayBD = new System.Windows.Forms.DateTimePicker();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.dtpNgayKT = new System.Windows.Forms.DateTimePicker();
			this.numudTienTu = new System.Windows.Forms.NumericUpDown();
			this.numudTienDen = new System.Windows.Forms.NumericUpDown();
			this.label6 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.cmbTimTrangThai = new System.Windows.Forms.ComboBox();
			this.cmbTimTen = new System.Windows.Forms.ComboBox();
			this.pnTimTongTien = new System.Windows.Forms.Panel();
			this.chkTimTongTien = new System.Windows.Forms.CheckBox();
			this.pnTimNgay = new System.Windows.Forms.Panel();
			this.chkTimNgay = new System.Windows.Forms.CheckBox();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numudTienTu)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numudTienDen)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.pnTimTongTien.SuspendLayout();
			this.pnTimNgay.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnTimkiem
			// 
			this.btnTimkiem.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Zoom_icon;
			this.btnTimkiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnTimkiem.Location = new System.Drawing.Point(726, 35);
			this.btnTimkiem.Name = "btnTimkiem";
			this.btnTimkiem.Size = new System.Drawing.Size(75, 27);
			this.btnTimkiem.TabIndex = 45;
			this.btnTimkiem.Text = "Tìm kiếm";
			this.btnTimkiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnTimkiem.UseVisualStyleBackColor = true;
			this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
			// 
			// btnIn
			// 
			this.btnIn.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.checking;
			this.btnIn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnIn.Location = new System.Drawing.Point(264, 16);
			this.btnIn.Name = "btnIn";
			this.btnIn.Size = new System.Drawing.Size(75, 37);
			this.btnIn.TabIndex = 9;
			this.btnIn.Text = "In Ấn";
			this.btnIn.UseVisualStyleBackColor = true;
			this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.btnIn);
			this.groupBox2.Controls.Add(this.btnXoa);
			this.groupBox2.Controls.Add(this.btnThoat);
			this.groupBox2.Controls.Add(this.btnLammoi);
			this.groupBox2.Controls.Add(this.btnExport);
			this.groupBox2.Location = new System.Drawing.Point(39, 322);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(807, 59);
			this.groupBox2.TabIndex = 52;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thao tác";
			// 
			// btnXoa
			// 
			this.btnXoa.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Button_Delete_icon;
			this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnXoa.Location = new System.Drawing.Point(21, 16);
			this.btnXoa.Name = "btnXoa";
			this.btnXoa.Size = new System.Drawing.Size(75, 37);
			this.btnXoa.TabIndex = 6;
			this.btnXoa.Text = "Xóa";
			this.btnXoa.UseVisualStyleBackColor = true;
			this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
			// 
			// btnThoat
			// 
			this.btnThoat.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.close;
			this.btnThoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnThoat.Location = new System.Drawing.Point(183, 16);
			this.btnThoat.Name = "btnThoat";
			this.btnThoat.Size = new System.Drawing.Size(75, 37);
			this.btnThoat.TabIndex = 7;
			this.btnThoat.Text = "Thoát";
			this.btnThoat.UseVisualStyleBackColor = true;
			this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
			// 
			// btnLammoi
			// 
			this.btnLammoi.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.Button_Refresh_icon;
			this.btnLammoi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnLammoi.Location = new System.Drawing.Point(102, 16);
			this.btnLammoi.Name = "btnLammoi";
			this.btnLammoi.Size = new System.Drawing.Size(75, 37);
			this.btnLammoi.TabIndex = 8;
			this.btnLammoi.Text = "Làm mới";
			this.btnLammoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnLammoi.UseVisualStyleBackColor = true;
			this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
			// 
			// btnExport
			// 
			this.btnExport.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.export;
			this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnExport.Location = new System.Drawing.Point(345, 16);
			this.btnExport.Name = "btnExport";
			this.btnExport.Size = new System.Drawing.Size(89, 37);
			this.btnExport.TabIndex = 3;
			this.btnExport.Text = "Export Excel";
			this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnExport.UseVisualStyleBackColor = true;
			this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.label8);
			this.groupBox3.Controls.Add(this.cmbBan);
			this.groupBox3.Controls.Add(this.label5);
			this.groupBox3.Controls.Add(this.txtTrangthai);
			this.groupBox3.Controls.Add(this.cmbNhanVien);
			this.groupBox3.Controls.Add(this.label4);
			this.groupBox3.Controls.Add(this.dtpNgay);
			this.groupBox3.Controls.Add(this.txtMaHD);
			this.groupBox3.Controls.Add(this.label13);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.txtTongtien);
			this.groupBox3.Location = new System.Drawing.Point(39, 90);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(807, 82);
			this.groupBox3.TabIndex = 49;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Thông tin chi tiết về Hóa Đơn";
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(542, 25);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(47, 13);
			this.label8.TabIndex = 11;
			this.label8.Text = "Tên bàn";
			// 
			// cmbBan
			// 
			this.cmbBan.FormattingEnabled = true;
			this.cmbBan.Location = new System.Drawing.Point(646, 18);
			this.cmbBan.Name = "cmbBan";
			this.cmbBan.Size = new System.Drawing.Size(121, 21);
			this.cmbBan.TabIndex = 12;
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(5, 51);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(79, 13);
			this.label5.TabIndex = 9;
			this.label5.Text = "Tên Nhân Viên";
			// 
			// txtTrangthai
			// 
			this.txtTrangthai.Location = new System.Drawing.Point(646, 45);
			this.txtTrangthai.Name = "txtTrangthai";
			this.txtTrangthai.Size = new System.Drawing.Size(121, 20);
			this.txtTrangthai.TabIndex = 2;
			// 
			// cmbNhanVien
			// 
			this.cmbNhanVien.FormattingEnabled = true;
			this.cmbNhanVien.Location = new System.Drawing.Point(90, 47);
			this.cmbNhanVien.Name = "cmbNhanVien";
			this.cmbNhanVien.Size = new System.Drawing.Size(100, 21);
			this.cmbNhanVien.TabIndex = 10;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(530, 48);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(59, 13);
			this.label4.TabIndex = 3;
			this.label4.Text = "Trạng Thái";
			// 
			// dtpNgay
			// 
			this.dtpNgay.CustomFormat = "MM/dd/yyyy";
			this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgay.Location = new System.Drawing.Point(360, 19);
			this.dtpNgay.Name = "dtpNgay";
			this.dtpNgay.Size = new System.Drawing.Size(100, 20);
			this.dtpNgay.TabIndex = 4;
			// 
			// txtMaHD
			// 
			this.txtMaHD.Location = new System.Drawing.Point(90, 19);
			this.txtMaHD.Name = "txtMaHD";
			this.txtMaHD.Size = new System.Drawing.Size(100, 20);
			this.txtMaHD.TabIndex = 2;
			// 
			// label13
			// 
			this.label13.AutoSize = true;
			this.label13.Location = new System.Drawing.Point(6, 25);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(65, 13);
			this.label13.TabIndex = 3;
			this.label13.Text = "Mã hóa đơn";
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(291, 48);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(52, 13);
			this.label11.TabIndex = 3;
			this.label11.Text = "Tổng tiền";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(294, 23);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(49, 13);
			this.label7.TabIndex = 3;
			this.label7.Text = "Ngày lập";
			// 
			// txtTongtien
			// 
			this.txtTongtien.Location = new System.Drawing.Point(360, 45);
			this.txtTongtien.Name = "txtTongtien";
			this.txtTongtien.Size = new System.Drawing.Size(100, 20);
			this.txtTongtien.TabIndex = 2;
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(39, 394);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(807, 267);
			this.dataGridView1.TabIndex = 47;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.LightSalmon;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.DarkRed;
			this.label2.Location = new System.Drawing.Point(39, 16);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(807, 71);
			this.label2.TabIndex = 48;
			this.label2.Text = "Danh Mục Hóa Đơn";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// errorProvider1
			// 
			this.errorProvider1.ContainerControl = this;
			// 
			// chkTimTen
			// 
			this.chkTimTen.AutoSize = true;
			this.chkTimTen.Location = new System.Drawing.Point(16, 36);
			this.chkTimTen.Name = "chkTimTen";
			this.chkTimTen.Size = new System.Drawing.Size(131, 17);
			this.chkTimTen.TabIndex = 53;
			this.chkTimTen.Text = "tìm theo tên nhân viên";
			this.chkTimTen.UseVisualStyleBackColor = true;
			this.chkTimTen.CheckedChanged += new System.EventHandler(this.chkTimTen_CheckedChanged);
			// 
			// chkTimTrangThai
			// 
			this.chkTimTrangThai.AutoSize = true;
			this.chkTimTrangThai.Location = new System.Drawing.Point(16, 71);
			this.chkTimTrangThai.Name = "chkTimTrangThai";
			this.chkTimTrangThai.Size = new System.Drawing.Size(113, 17);
			this.chkTimTrangThai.TabIndex = 55;
			this.chkTimTrangThai.Text = "tìm theo trạng thái ";
			this.chkTimTrangThai.UseVisualStyleBackColor = true;
			this.chkTimTrangThai.CheckedChanged += new System.EventHandler(this.chkTimTrangThai_CheckedChanged);
			// 
			// dtpNgayBD
			// 
			this.dtpNgayBD.CustomFormat = "MM/dd/yyyy";
			this.dtpNgayBD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayBD.Location = new System.Drawing.Point(90, 26);
			this.dtpNgayBD.Name = "dtpNgayBD";
			this.dtpNgayBD.Size = new System.Drawing.Size(100, 20);
			this.dtpNgayBD.TabIndex = 13;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(21, 64);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(55, 13);
			this.label1.TabIndex = 13;
			this.label1.Text = "Đến Ngày";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(24, 29);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(48, 13);
			this.label3.TabIndex = 14;
			this.label3.Text = "Từ Ngày";
			// 
			// dtpNgayKT
			// 
			this.dtpNgayKT.CustomFormat = "MM/dd/yyyy";
			this.dtpNgayKT.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayKT.Location = new System.Drawing.Point(90, 59);
			this.dtpNgayKT.Name = "dtpNgayKT";
			this.dtpNgayKT.Size = new System.Drawing.Size(100, 20);
			this.dtpNgayKT.TabIndex = 56;
			// 
			// numudTienTu
			// 
			this.numudTienTu.Location = new System.Drawing.Point(84, 26);
			this.numudTienTu.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
			this.numudTienTu.Name = "numudTienTu";
			this.numudTienTu.Size = new System.Drawing.Size(120, 20);
			this.numudTienTu.TabIndex = 57;
			// 
			// numudTienDen
			// 
			this.numudTienDen.Location = new System.Drawing.Point(84, 63);
			this.numudTienDen.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
			this.numudTienDen.Name = "numudTienDen";
			this.numudTienDen.Size = new System.Drawing.Size(120, 20);
			this.numudTienDen.TabIndex = 58;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(6, 32);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(64, 13);
			this.label6.TabIndex = 14;
			this.label6.Text = "Tổng tiền từ";
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(35, 69);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(26, 13);
			this.label9.TabIndex = 13;
			this.label9.Text = "đến";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.cmbTimTrangThai);
			this.groupBox1.Controls.Add(this.cmbTimTen);
			this.groupBox1.Controls.Add(this.pnTimTongTien);
			this.groupBox1.Controls.Add(this.pnTimNgay);
			this.groupBox1.Controls.Add(this.chkTimTen);
			this.groupBox1.Controls.Add(this.btnTimkiem);
			this.groupBox1.Controls.Add(this.chkTimTrangThai);
			this.groupBox1.Location = new System.Drawing.Point(39, 187);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(807, 129);
			this.groupBox1.TabIndex = 59;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Tìm Kiếm";
			// 
			// cmbTimTrangThai
			// 
			this.cmbTimTrangThai.FormattingEnabled = true;
			this.cmbTimTrangThai.Items.AddRange(new object[] {
            "Ðã thanh toán",
            "Chưa thanh toán"});
			this.cmbTimTrangThai.Location = new System.Drawing.Point(148, 69);
			this.cmbTimTrangThai.Name = "cmbTimTrangThai";
			this.cmbTimTrangThai.Size = new System.Drawing.Size(121, 21);
			this.cmbTimTrangThai.TabIndex = 62;
			// 
			// cmbTimTen
			// 
			this.cmbTimTen.FormattingEnabled = true;
			this.cmbTimTen.Location = new System.Drawing.Point(148, 32);
			this.cmbTimTen.Name = "cmbTimTen";
			this.cmbTimTen.Size = new System.Drawing.Size(121, 21);
			this.cmbTimTen.TabIndex = 61;
			this.cmbTimTen.SelectedIndexChanged += new System.EventHandler(this.cmbTimTen_SelectedIndexChanged);
			// 
			// pnTimTongTien
			// 
			this.pnTimTongTien.Controls.Add(this.chkTimTongTien);
			this.pnTimTongTien.Controls.Add(this.numudTienTu);
			this.pnTimTongTien.Controls.Add(this.numudTienDen);
			this.pnTimTongTien.Controls.Add(this.label9);
			this.pnTimTongTien.Controls.Add(this.label6);
			this.pnTimTongTien.Location = new System.Drawing.Point(500, 12);
			this.pnTimTongTien.Name = "pnTimTongTien";
			this.pnTimTongTien.Size = new System.Drawing.Size(220, 111);
			this.pnTimTongTien.TabIndex = 60;
			// 
			// chkTimTongTien
			// 
			this.chkTimTongTien.AutoSize = true;
			this.chkTimTongTien.Location = new System.Drawing.Point(16, 3);
			this.chkTimTongTien.Name = "chkTimTongTien";
			this.chkTimTongTien.Size = new System.Drawing.Size(111, 17);
			this.chkTimTongTien.TabIndex = 60;
			this.chkTimTongTien.Text = "Tìm theo tổng tiền";
			this.chkTimTongTien.UseVisualStyleBackColor = true;
			this.chkTimTongTien.CheckedChanged += new System.EventHandler(this.chkTimTongTien_CheckedChanged);
			// 
			// pnTimNgay
			// 
			this.pnTimNgay.Controls.Add(this.chkTimNgay);
			this.pnTimNgay.Controls.Add(this.label1);
			this.pnTimNgay.Controls.Add(this.dtpNgayBD);
			this.pnTimNgay.Controls.Add(this.dtpNgayKT);
			this.pnTimNgay.Controls.Add(this.label3);
			this.pnTimNgay.Location = new System.Drawing.Point(275, 12);
			this.pnTimNgay.Name = "pnTimNgay";
			this.pnTimNgay.Size = new System.Drawing.Size(200, 111);
			this.pnTimNgay.TabIndex = 10;
			// 
			// chkTimNgay
			// 
			this.chkTimNgay.AutoSize = true;
			this.chkTimNgay.Location = new System.Drawing.Point(24, 3);
			this.chkTimNgay.Name = "chkTimNgay";
			this.chkTimNgay.Size = new System.Drawing.Size(93, 17);
			this.chkTimNgay.TabIndex = 59;
			this.chkTimNgay.Text = "Tìm theo ngày";
			this.chkTimNgay.UseVisualStyleBackColor = true;
			this.chkTimNgay.CheckedChanged += new System.EventHandler(this.chkTimNgay_CheckedChanged);
			// 
			// frmHoaDon
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(885, 706);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.label2);
			this.Name = "frmHoaDon";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmHoaDon";
			this.Load += new System.EventHandler(this.frmHoaDon_Load);
			this.groupBox2.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numudTienTu)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numudTienDen)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnTimTongTien.ResumeLayout(false);
			this.pnTimTongTien.PerformLayout();
			this.pnTimNgay.ResumeLayout(false);
			this.pnTimNgay.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btnTimkiem;
		private System.Windows.Forms.Button btnIn;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.Button btnXoa;
		private System.Windows.Forms.Button btnThoat;
		private System.Windows.Forms.Button btnLammoi;
		private System.Windows.Forms.Button btnExport;
		private System.Windows.Forms.GroupBox groupBox3;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.ComboBox cmbNhanVien;
		private System.Windows.Forms.TextBox txtMaHD;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.ErrorProvider errorProvider1;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.ComboBox cmbBan;
		private System.Windows.Forms.TextBox txtTrangthai;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.DateTimePicker dtpNgay;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtTongtien;
		private System.Windows.Forms.CheckBox chkTimTen;
		private System.Windows.Forms.CheckBox chkTimTrangThai;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.NumericUpDown numudTienDen;
		private System.Windows.Forms.NumericUpDown numudTienTu;
		private System.Windows.Forms.DateTimePicker dtpNgayKT;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DateTimePicker dtpNgayBD;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.CheckBox chkTimTongTien;
		private System.Windows.Forms.CheckBox chkTimNgay;
		private System.Windows.Forms.Panel pnTimTongTien;
		private System.Windows.Forms.Panel pnTimNgay;
		private System.Windows.Forms.ComboBox cmbTimTrangThai;
		private System.Windows.Forms.ComboBox cmbTimTen;
	}
}