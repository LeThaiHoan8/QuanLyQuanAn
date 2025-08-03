using APP_QLBAN_DIEM_TAM_SANG.folder_form;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_in_an_report_
{
	public partial class InDanhSachHoaDon : Form
	{

		public string TenNhanVien { get; set; }
		public string TrangThai { get; set; }
		public DateTime? NgayTu { get; set; }
		public DateTime? NgayDen { get; set; }
		public double? TongTienTu { get; set; }
		public double? TongTienDen { get; set; }

		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection sqlCon = null;

		

		public InDanhSachHoaDon()
		{
			InitializeComponent();
		}

		private void InDanhSachHoaDon_Load(object sender, EventArgs e)
		{

			try
			{
				// Kiểm tra kết nối SQL
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				// Câu lệnh SQL để lấy dữ liệu
				string sql = "select hd.MAHD,nv.TENNV,hd.NGAY,hd.TONGTIEN,b.TENBAN,hd.TRANGTHAI from HOADON hd, nhanvien nv, ban b " +
				" where hd.MANV=nv.MANV and hd.MABAN=b.MABAN ";


				// Tạo SqlDataAdapter để thực hiện truy vấn và điền dữ liệu vào DataSet
				SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
				DataSet ds = new DataSet();
				adapter.Fill(ds, "HOADON");


				this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportDanhSachHoaDon.rdlc";

				ReportDataSource rds = new ReportDataSource("DataSetHoaDon", ds.Tables["HOADON"]);


				// Thêm ReportDataSource vào ReportViewer
				this.reportViewer1.LocalReport.DataSources.Clear();
				this.reportViewer1.LocalReport.DataSources.Add(rds);

				// Làm mới báo cáo

				this.reportViewer1.RefreshReport();
			}
			catch
			{
				MessageBox.Show("Không tìm thấy");
			}

		}


		#region backup
		/*	private void InDanhSachHoaDon_Load2(object sender, EventArgs e)
		{
			try
			{
				// Kiểm tra kết nối SQL
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				// Mở kết nối nếu chưa mở
				if (sqlCon.State == ConnectionState.Closed)
				{
					sqlCon.Open();
				}

				// Biến chứa các điều kiện tìm kiếm
				string condition = "1=1"; // Điều kiện mặc định để tránh lỗi cú pháp SQL

				// Tìm kiếm theo tên nhân viên
				string tenNhanVien = txtTenNhanVien?.Text?.Trim(); // Thay bằng TextBox nhập tên nhân viên
				if (!string.IsNullOrEmpty(tenNhanVien))
				{
					condition += $" AND nv.TENNV LIKE N'%{tenNhanVien}%'";
				}

				// Tìm kiếm theo trạng thái hóa đơn
				string trangThai = cboTrangThai?.SelectedItem?.ToString(); // Thay bằng ComboBox trạng thái
				if (!string.IsNullOrEmpty(trangThai))
				{
					condition += $" AND hd.TRANGTHAI = N'{trangThai}'";
				}

				// Tìm kiếm theo khoảng ngày lập hóa đơn
				DateTime? ngayTu = dtpNgayTu?.Value; // Thay bằng DateTimePicker
				DateTime? ngayDen = dtpNgayDen?.Value; // Thay bằng DateTimePicker
				if (ngayTu.HasValue && ngayDen.HasValue)
				{
					condition += $" AND hd.NGAY BETWEEN '{ngayTu.Value:yyyy-MM-dd}' AND '{ngayDen.Value:yyyy-MM-dd}'";
				}

				// Tìm kiếm theo khoảng tổng tiền
				double tongTienTu = 0, tongTienDen = 0;
				if (double.TryParse(txtTongTienTu?.Text, out tongTienTu) && double.TryParse(txtTongTienDen?.Text, out tongTienDen))
				{
					condition += $" AND hd.TONGTIEN BETWEEN {tongTienTu} AND {tongTienDen}";
				}

				// Câu lệnh SQL kết hợp điều kiện
				string sql = $@"
            SELECT hd.MAHD, nv.TENNV, hd.NGAY, hd.TONGTIEN, b.TENBAN, hd.TRANGTHAI
            FROM HOADON hd
            INNER JOIN NHANVIEN nv ON hd.MANV = nv.MANV
            INNER JOIN BAN b ON hd.MABAN = b.MABAN
            WHERE {condition}";

				// Tạo SqlDataAdapter để thực hiện truy vấn và điền dữ liệu vào DataSet
				SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
				DataSet ds = new DataSet();
				adapter.Fill(ds, "HOADON");

				// Cấu hình ReportViewer
				this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportDanhSachHoaDon.rdlc";

				ReportDataSource rds = new ReportDataSource("DataSetHoaDon", ds.Tables["HOADON"]);

				this.reportViewer1.LocalReport.DataSources.Clear();
				this.reportViewer1.LocalReport.DataSources.Add(rds);

				// Làm mới báo cáo
				this.reportViewer1.RefreshReport();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi: {ex.Message}");
			}
			finally
			{
				// Đóng kết nối nếu cần
				if (sqlCon != null && sqlCon.State == ConnectionState.Open)
				{
					sqlCon.Close();
				}
			}
		}*/


		/*private void InDanhSachHoaDon_LoadDemo(object sender, EventArgs e)
		{
			try
			{
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				if (sqlCon.State == ConnectionState.Closed)
				{
					sqlCon.Open();
				}

				string condition = "1=1"; // Điều kiện mặc định

				if (!string.IsNullOrEmpty(TenNhanVien))
				{
					condition += $" AND nv.TENNV LIKE N'%{TenNhanVien}%'";
				}

				if (!string.IsNullOrEmpty(TrangThai))
				{
					condition += $" AND hd.TRANGTHAI = N'{TrangThai}'";
				}

				if (NgayTu.HasValue && NgayDen.HasValue)
				{
					condition += $" AND hd.NGAY BETWEEN '{NgayTu.Value:yyyy-MM-dd}' AND '{NgayDen.Value:yyyy-MM-dd}'";
				}

				if (TongTienTu.HasValue && TongTienDen.HasValue)
				{
					condition += $" AND hd.TONGTIEN BETWEEN {TongTienTu.Value} AND {TongTienDen.Value}";
				}

				string sql = $@"
                SELECT hd.MAHD, nv.TENNV, hd.NGAY, hd.TONGTIEN, b.TENBAN, hd.TRANGTHAI
                FROM HOADON hd
                INNER JOIN NHANVIEN nv ON hd.MANV = nv.MANV
                INNER JOIN BAN b ON hd.MABAN = b.MABAN
                WHERE {condition}";

				SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
				DataSet ds = new DataSet();
				adapter.Fill(ds, "HOADON");

				this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportDanhSachHoaDon.rdlc";
				ReportDataSource rds = new ReportDataSource("DataSetHoaDon", ds.Tables["HOADON"]);

				this.reportViewer1.LocalReport.DataSources.Clear();
				this.reportViewer1.LocalReport.DataSources.Add(rds);
				this.reportViewer1.RefreshReport();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi: {ex.Message}");
			}
			


		}
		*/

		#endregion
	}
}
