namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	partial class frmMain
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
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.mnQLDatBan = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQuanLy = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLKhach = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLNhanVien = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLSanPham = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLKhuyenMai = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLNhap_Xuat_Kho = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLKho = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLNguyenLieu = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLNhaCungCap = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLPhieuNhap = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLPhieuXuat = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLHoaDon = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLThongKe = new System.Windows.Forms.ToolStripMenuItem();
			this.mnDoanhThuNam = new System.Windows.Forms.ToolStripMenuItem();
			this.mnBDCThongKeSP = new System.Windows.Forms.ToolStripMenuItem();
			this.mnThongKeNV = new System.Windows.Forms.ToolStripMenuItem();
			this.mnCotTopDT = new System.Windows.Forms.ToolStripMenuItem();
			this.mnQLPhanQuyen = new System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnQLDatBan,
            this.mnQuanLy,
            this.mnQLNhap_Xuat_Kho,
            this.mnQLHoaDon,
            this.mnQLThongKe,
            this.mnQLPhanQuyen});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(1129, 24);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// mnQLDatBan
			// 
			this.mnQLDatBan.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.booking;
			this.mnQLDatBan.Name = "mnQLDatBan";
			this.mnQLDatBan.Size = new System.Drawing.Size(119, 20);
			this.mnQLDatBan.Text = "Quản lý đặt bàn";
			this.mnQLDatBan.Click += new System.EventHandler(this.mnQLDatBan_Click);
			// 
			// mnQuanLy
			// 
			this.mnQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnQLKhach,
            this.mnQLNhanVien,
            this.mnQLSanPham,
            this.mnQLKhuyenMai,
            this.mnQLDanhMuc});
			this.mnQuanLy.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.management;
			this.mnQuanLy.Name = "mnQuanLy";
			this.mnQuanLy.Size = new System.Drawing.Size(113, 20);
			this.mnQuanLy.Text = "Quản lý chung";
			this.mnQuanLy.Click += new System.EventHandler(this.mnQuanLy_Click);
			// 
			// mnQLKhach
			// 
			this.mnQLKhach.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.client;
			this.mnQLKhach.Name = "mnQLKhach";
			this.mnQLKhach.Size = new System.Drawing.Size(180, 22);
			this.mnQLKhach.Text = "Quản lý khách hàng";
			this.mnQLKhach.Click += new System.EventHandler(this.mnQLKhach_Click_1);
			// 
			// mnQLNhanVien
			// 
			this.mnQLNhanVien.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.manager;
			this.mnQLNhanVien.Name = "mnQLNhanVien";
			this.mnQLNhanVien.Size = new System.Drawing.Size(180, 22);
			this.mnQLNhanVien.Text = "Quản lý nhân viên";
			this.mnQLNhanVien.Click += new System.EventHandler(this.mnQLNhanVien_Click_1);
			// 
			// mnQLSanPham
			// 
			this.mnQLSanPham.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.diet;
			this.mnQLSanPham.Name = "mnQLSanPham";
			this.mnQLSanPham.Size = new System.Drawing.Size(180, 22);
			this.mnQLSanPham.Text = "Quản lý sản phẩm";
			this.mnQLSanPham.Click += new System.EventHandler(this.mnQLSanPham_Click_1);
			// 
			// mnQLKhuyenMai
			// 
			this.mnQLKhuyenMai.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.promo_code;
			this.mnQLKhuyenMai.Name = "mnQLKhuyenMai";
			this.mnQLKhuyenMai.Size = new System.Drawing.Size(180, 22);
			this.mnQLKhuyenMai.Text = "Quản lý khuyến mãi";
			this.mnQLKhuyenMai.Click += new System.EventHandler(this.mnQLKhuyenMai_Click_1);
			// 
			// mnQLDanhMuc
			// 
			this.mnQLDanhMuc.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.classification;
			this.mnQLDanhMuc.Name = "mnQLDanhMuc";
			this.mnQLDanhMuc.Size = new System.Drawing.Size(180, 22);
			this.mnQLDanhMuc.Text = "Quản lý danh mục";
			this.mnQLDanhMuc.Click += new System.EventHandler(this.mnQLDanhMuc_Click);
			// 
			// mnQLNhap_Xuat_Kho
			// 
			this.mnQLNhap_Xuat_Kho.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnQLKho,
            this.mnQLNguyenLieu,
            this.mnQLNhaCungCap,
            this.mnQLPhieuNhap,
            this.mnQLPhieuXuat});
			this.mnQLNhap_Xuat_Kho.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.effectiveness1;
			this.mnQLNhap_Xuat_Kho.Name = "mnQLNhap_Xuat_Kho";
			this.mnQLNhap_Xuat_Kho.Size = new System.Drawing.Size(157, 20);
			this.mnQLNhap_Xuat_Kho.Text = "Quản lý nhập-xuất kho";
			this.mnQLNhap_Xuat_Kho.Click += new System.EventHandler(this.quảnLýNguyênLiệuToolStripMenuItem_Click);
			// 
			// mnQLKho
			// 
			this.mnQLKho.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.storage;
			this.mnQLKho.Name = "mnQLKho";
			this.mnQLKho.Size = new System.Drawing.Size(190, 22);
			this.mnQLKho.Text = "Quản lý kho";
			this.mnQLKho.Click += new System.EventHandler(this.mnQLKho_Click);
			// 
			// mnQLNguyenLieu
			// 
			this.mnQLNguyenLieu.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.grocery;
			this.mnQLNguyenLieu.Name = "mnQLNguyenLieu";
			this.mnQLNguyenLieu.Size = new System.Drawing.Size(190, 22);
			this.mnQLNguyenLieu.Text = "Quản lý nguyên liệu";
			this.mnQLNguyenLieu.Click += new System.EventHandler(this.mnQLNguyenLieu_Click);
			// 
			// mnQLNhaCungCap
			// 
			this.mnQLNhaCungCap.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.manufacture;
			this.mnQLNhaCungCap.Name = "mnQLNhaCungCap";
			this.mnQLNhaCungCap.Size = new System.Drawing.Size(190, 22);
			this.mnQLNhaCungCap.Text = "Quản lý nhà cung cấp";
			this.mnQLNhaCungCap.Click += new System.EventHandler(this.mnQLNhaCungCap_Click);
			// 
			// mnQLPhieuNhap
			// 
			this.mnQLPhieuNhap.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.import__1_;
			this.mnQLPhieuNhap.Name = "mnQLPhieuNhap";
			this.mnQLPhieuNhap.Size = new System.Drawing.Size(190, 22);
			this.mnQLPhieuNhap.Text = "Quản lý nhập kho";
			this.mnQLPhieuNhap.Click += new System.EventHandler(this.mnQLPhieuNhap_Click);
			// 
			// mnQLPhieuXuat
			// 
			this.mnQLPhieuXuat.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.business;
			this.mnQLPhieuXuat.Name = "mnQLPhieuXuat";
			this.mnQLPhieuXuat.Size = new System.Drawing.Size(190, 22);
			this.mnQLPhieuXuat.Text = "Quản lý xuất kho";
			this.mnQLPhieuXuat.Click += new System.EventHandler(this.mnQLPhieuXuat_Click);
			// 
			// mnQLHoaDon
			// 
			this.mnQLHoaDon.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.bill1;
			this.mnQLHoaDon.Name = "mnQLHoaDon";
			this.mnQLHoaDon.Size = new System.Drawing.Size(126, 20);
			this.mnQLHoaDon.Text = "Quản lý Hóa Đơn";
			this.mnQLHoaDon.Click += new System.EventHandler(this.mnQLHoaDon_Click_1);
			// 
			// mnQLThongKe
			// 
			this.mnQLThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnThongKeNV,
            this.mnDoanhThuNam,
            this.mnBDCThongKeSP,
            this.mnCotTopDT});
			this.mnQLThongKe.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.pie_chart;
			this.mnQLThongKe.Name = "mnQLThongKe";
			this.mnQLThongKe.Size = new System.Drawing.Size(126, 20);
			this.mnQLThongKe.Text = "Quản lý thống kê";
			this.mnQLThongKe.Click += new System.EventHandler(this.mnQLThongKe_Click);
			// 
			// mnDoanhThuNam
			// 
			this.mnDoanhThuNam.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.statistics1;
			this.mnDoanhThuNam.Name = "mnDoanhThuNam";
			this.mnDoanhThuNam.Size = new System.Drawing.Size(296, 22);
			this.mnDoanhThuNam.Text = "Biểu đồ thống kê doanh thu theo Năm";
			this.mnDoanhThuNam.Click += new System.EventHandler(this.mnDoanhThuNam_Click);
			// 
			// mnBDCThongKeSP
			// 
			this.mnBDCThongKeSP.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.statistics2;
			this.mnBDCThongKeSP.Name = "mnBDCThongKeSP";
			this.mnBDCThongKeSP.Size = new System.Drawing.Size(296, 22);
			this.mnBDCThongKeSP.Text = "Biểu đồ cột Thống Kê Sản Phẩm Bán Chạy";
			this.mnBDCThongKeSP.Click += new System.EventHandler(this.mnBDCThongKeSP_Click);
			// 
			// mnThongKeNV
			// 
			this.mnThongKeNV.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.pie_chart__1_;
			this.mnThongKeNV.Name = "mnThongKeNV";
			this.mnThongKeNV.Size = new System.Drawing.Size(296, 22);
			this.mnThongKeNV.Text = "Biểu đồ tròn Thống Kê Nhân Viên";
			this.mnThongKeNV.Click += new System.EventHandler(this.mnThongKeNV_Click);
			// 
			// mnCotTopDT
			// 
			this.mnCotTopDT.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.statistics3;
			this.mnCotTopDT.Name = "mnCotTopDT";
			this.mnCotTopDT.Size = new System.Drawing.Size(296, 22);
			this.mnCotTopDT.Text = "Biểu đồ cột Thống Kê Top Doanh Thu";
			this.mnCotTopDT.Click += new System.EventHandler(this.mnCotTopDT_Click);
			// 
			// mnQLPhanQuyen
			// 
			this.mnQLPhanQuyen.Image = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.software_engineer;
			this.mnQLPhanQuyen.Name = "mnQLPhanQuyen";
			this.mnQLPhanQuyen.Size = new System.Drawing.Size(144, 20);
			this.mnQLPhanQuyen.Text = "Quản lý Phân Quyền";
			this.mnQLPhanQuyen.Click += new System.EventHandler(this.mnQLPhanQuyen_Click);
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
			// 
			// frmMain
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = global::APP_QLBAN_DIEM_TAM_SANG.Properties.Resources.background;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(1129, 450);
			this.Controls.Add(this.menuStrip1);
			this.DoubleBuffered = true;
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "frmMain";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmMain";
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem mnQLDatBan;
		private System.Windows.Forms.ToolStripMenuItem mnQLNhap_Xuat_Kho;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.ToolStripMenuItem mnQLNguyenLieu;
		private System.Windows.Forms.ToolStripMenuItem mnQLKho;
		private System.Windows.Forms.ToolStripMenuItem mnQLPhieuNhap;
		private System.Windows.Forms.ToolStripMenuItem mnQLNhaCungCap;
		private System.Windows.Forms.ToolStripMenuItem mnQLPhanQuyen;
		private System.Windows.Forms.ToolStripMenuItem mnQLThongKe;
		private System.Windows.Forms.ToolStripMenuItem mnQLPhieuXuat;
		private System.Windows.Forms.ToolStripMenuItem mnQuanLy;
		private System.Windows.Forms.ToolStripMenuItem mnQLKhach;
		private System.Windows.Forms.ToolStripMenuItem mnQLNhanVien;
		private System.Windows.Forms.ToolStripMenuItem mnQLSanPham;
		private System.Windows.Forms.ToolStripMenuItem mnQLKhuyenMai;
		private System.Windows.Forms.ToolStripMenuItem mnDoanhThuNam;
		private System.Windows.Forms.ToolStripMenuItem mnThongKeNV;
		private System.Windows.Forms.ToolStripMenuItem mnQLDanhMuc;
		private System.Windows.Forms.ToolStripMenuItem mnBDCThongKeSP;
		private System.Windows.Forms.ToolStripMenuItem mnQLHoaDon;
		private System.Windows.Forms.ToolStripMenuItem mnCotTopDT;
	}
}