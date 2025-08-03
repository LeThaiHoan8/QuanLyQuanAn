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
	public partial class InPhieuXuat : Form
	{
		private string MaPX; // Biến lưu mã phiếu xuất cục bộ
		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";
		SqlConnection sqlCon = null;

		public InPhieuXuat(string MaPX)
		{
			InitializeComponent();
			this.MaPX = MaPX;
		}

		private void InPhieuXuat_Load(object sender, EventArgs e)
		{
			
				// Kiểm tra kết nối SQL
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				// Câu lệnh SQL để lấy dữ liệu phiếu xuất và chi tiết phiếu xuất
				string sql = @"
    SELECT DISTINCT
        px.MAPHIEUXUAT, 
        px.TENPHIEUXUAT, 
        px.NGAYXUAT, 
        nv.TENNV, 
        nl.TENNGUYENLIEU, 
        ctx.SOLUONGXUAT
      
      
    FROM PHIEUXUAT px
    JOIN NHANVIEN nv ON px.MANV = nv.MANV
    JOIN CHITIETPHIEUXUAT ctx ON px.MAPHIEUXUAT = ctx.MAPHIEUXUAT
    JOIN NGUYENLIEU nl ON ctx.MANGUYENLIEU = nl.MANGUYENLIEU
    WHERE px.MAPHIEUXUAT = @MaPX";

				try
				{
					// Khởi tạo SqlDataAdapter và thêm tham số
					SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
					adapter.SelectCommand.Parameters.AddWithValue("@MaPX", MaPX);

					// Tạo DataSet và điền dữ liệu
					DataSet ds = new DataSet();
					adapter.Fill(ds, "DataTablePhieuXuat");

					// Cấu hình ReportViewer
					this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportPhieuXuat.rdlc";

					ReportDataSource rds = new ReportDataSource("DataSetPhieuXuat", ds.Tables["DataTablePhieuXuat"]);
					this.reportViewer1.LocalReport.DataSources.Clear();
					this.reportViewer1.LocalReport.DataSources.Add(rds);

					// Làm mới ReportViewer
					this.reportViewer1.RefreshReport();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Đã xảy ra lỗi khi tải dữ liệu: " + ex.Message);
				}

				/*// Kiểm tra kết nối SQL
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				try
				{
					// Câu lệnh SQL để lấy dữ liệu phiếu xuất và chi tiết phiếu xuất
					string sql = @"
					SELECT 
						px.MAPHIEUXUAT, 
						px.TENPHIEUXUAT, 
						px.NGAYXUAT, 
						nv.TENNV, 
						nl.TENNGUYENLIEU, 
						ctx.SOLUONGXUAT 
					FROM PHIEUXUAT px
					JOIN NHANVIEN nv ON px.MANV = nv.MANV
					JOIN CHITIETPHIEUXUAT ctx ON px.MAPHIEUXUAT = ctx.MAPHIEUXUAT
					JOIN NGUYENLIEU nl ON ctx.MANGUYENLIEU = nl.MANGUYENLIEU
					WHERE px.MAPHIEUXUAT = @MaPX";

					// Khởi tạo SqlDataAdapter và thêm tham số
					SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
					adapter.SelectCommand.Parameters.AddWithValue("@MaPX", MaPX);

					// Tạo DataSet và điền dữ liệu cho bảng chính
					DataSet ds = new DataSet();
					adapter.Fill(ds, "DataTablePhieuXuat");

					// Truy vấn riêng để lấy tên nhân viên và mã phiếu xuất duy nhất
					string sqlHeader = @"
					SELECT TOP 1 
						px.MAPHIEUXUAT, 
						nv.TENNV 
					FROM PHIEUXUAT px
					JOIN NHANVIEN nv ON px.MANV = nv.MANV
					WHERE px.MAPHIEUXUAT = @MaPX";

					SqlDataAdapter headerAdapter = new SqlDataAdapter(sqlHeader, sqlCon);
					headerAdapter.SelectCommand.Parameters.AddWithValue("@MaPX", MaPX);

					// Điền dữ liệu cho bảng Header
					DataTable headerTable = new DataTable();
					headerAdapter.Fill(headerTable);

					// Cấu hình ReportViewer
					this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportPhieuXuat.rdlc";

					// Gán dữ liệu vào ReportViewer
					ReportDataSource rdsMain = new ReportDataSource("DataSetPhieuXuat", ds.Tables["DataTablePhieuXuat"]);
					ReportDataSource rdsHeader = new ReportDataSource("DataSetHeader", headerTable);

					this.reportViewer1.LocalReport.DataSources.Clear();
					this.reportViewer1.LocalReport.DataSources.Add(rdsMain);
					this.reportViewer1.LocalReport.DataSources.Add(rdsHeader);

					// Làm mới ReportViewer
					this.reportViewer1.RefreshReport();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Đã xảy ra lỗi khi tải dữ liệu: " + ex.Message);
				}*/

			
		}
	}
}
