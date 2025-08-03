using APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmMain : Form
	{

		private string userRole;
		private string maBan;

		public frmMain(string role)
		{
			InitializeComponent();
			userRole = role;
			ApplyRolePermissions();
		}

		private void ApplyRolePermissions()
		{
			switch (userRole)
			{
				case "Admin":
					// Admin có toàn quyền
					break;

				case "User":
					break;

				case "NhanVien":
					mnQLPhanQuyen.Visible = false;

					mnQLNhanVien.Visible = false;

					mnQLSanPham.Visible = false;

					mnQLKhuyenMai.Visible = false;

					mnQLThongKe.Visible = false;

					mnQLHoaDon.Visible = false;

					break;




				default:
					// Quyền mặc định hoặc không có quyền

					break;
			}
		}

		private void quảnLýNguyênLiệuToolStripMenuItem_Click(object sender, EventArgs e)
		{

		}

		

		private void mnQLDatBan_Click(object sender, EventArgs e)
		{
			frmDatBan frm = new frmDatBan(maBan);
			frm.ShowDialog();
		}

	

		

		

		private void mnQLNguyenLieu_Click(object sender, EventArgs e)
		{
			frmNguyenlieu frm = new frmNguyenlieu();
			frm.Show();
		}

		private void mnQLKho_Click(object sender, EventArgs e)
		{
			frmKho frmKho = new frmKho();
			frmKho.ShowDialog();

		}

		private void mnQLPhieuNhap_Click(object sender, EventArgs e)
		{
			frmPhieuNhap frm = new frmPhieuNhap();
			frm.Show();
		}

		private void mnQLNhaCungCap_Click(object sender, EventArgs e)
		{
			frmNhaCungCap frm = new frmNhaCungCap();
			frm.ShowDialog();
		}

		private void mnQLPhanQuyen_Click(object sender, EventArgs e)
		{
			frmAdminphanquyen frm = new frmAdminphanquyen();
			frm.ShowDialog();
		}

		private void mnQLThongKe_Click(object sender, EventArgs e)
		{

		}

		private void mnDoanhThuThang_Click(object sender, EventArgs e)
		{
			CotThongKeTheoThang thongKeDoanhThu = new CotThongKeTheoThang();
			thongKeDoanhThu.ShowDialog();
		}



		private void mnQLPhieuXuat_Click(object sender, EventArgs e)
		{
			frmPhieuXuat frm = new frmPhieuXuat();
			frm.Show();
		}

		private void mnQLHoaDon_Click(object sender, EventArgs e)
		{
			frmHoaDon frm = new frmHoaDon();
			frm.ShowDialog();
		}

		private void mnDoanhThuNam_Click(object sender, EventArgs e)
		{
			CotThongKeTheoNam thongKeTheoNam = new CotThongKeTheoNam();
			thongKeTheoNam.ShowDialog();
		}

		private void mnThongKeNV_Click(object sender, EventArgs e)
		{
			TronThongKeNhanVien frm	= new TronThongKeNhanVien();
			frm.ShowDialog();
		}

		private void mnQLKhach_Click_1(object sender, EventArgs e)
		{
			frmKhach frm = new frmKhach();
			frm.ShowDialog();
		}

		private void mnQLNhanVien_Click_1(object sender, EventArgs e)
		{
			frmNhanvien frm = new frmNhanvien();
			frm.ShowDialog();
		}

		private void mnQLSanPham_Click_1(object sender, EventArgs e)
		{
			frmSanPham frm = new frmSanPham();
			frm.ShowDialog();
		}

		private void mnQLKhuyenMai_Click_1(object sender, EventArgs e)
		{
			frmKhuyenMai frm = new frmKhuyenMai();
			frm.ShowDialog();
		}

		private void mnQuanLy_Click(object sender, EventArgs e)
		{

		}

		private void mnQLDanhMuc_Click(object sender, EventArgs e)
		{
			frmDanhmuc frm= new frmDanhmuc();	
			frm.ShowDialog();
		}

		private void mnBDCThongKeSP_Click(object sender, EventArgs e)
		{
			ThongKeSanPhamBanChay frm=new ThongKeSanPhamBanChay();
			frm.ShowDialog();
		}

		private void mnQLHoaDon_Click_1(object sender, EventArgs e)
		{
			frmHoaDon frm = new frmHoaDon();
			frm.ShowDialog();
		}

		private void mnCotTopDT_Click(object sender, EventArgs e)
		{
			CotThongKeTopDoanhThu frm= new CotThongKeTopDoanhThu();
			frm.ShowDialog();
		}
	}
}
