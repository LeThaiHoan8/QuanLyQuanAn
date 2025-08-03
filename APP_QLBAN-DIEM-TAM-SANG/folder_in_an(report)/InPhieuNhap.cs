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
	public partial class InPhieuNhap : Form
	{
		private string MaPN; // Biến lưu mã bàn cục bộ
							  //private string tenNV; // Biến lưu mã bàn cục bộ

		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";
		SqlConnection sqlCon = null;
		public InPhieuNhap(string MaPN)
		{
			InitializeComponent();
			this.MaPN = MaPN;
		}

		private void InPhieuNhap_Load(object sender, EventArgs e)
		{
			// Kiểm tra kết nối SQL
			if (sqlCon == null)
			{
				sqlCon = new SqlConnection(strCon);
			}

			// Câu lệnh SQL để lấy dữ liệu phiếu nhập và chi tiết phiếu nhập
			string sql = @"
        SELECT DISTINCT
            pn.MAPHIEUNHAP, 
            pn.TENPHIEUNHAP, 
            pn.NGAYNHAP, 
            nv.TENNV, 
            nl.TENNGUYENLIEU, 
            cthn.SOLUONG, 
            cthn.DONGIA, 
            cthn.THANHTIEN, 
            ncc.TENNCC 
        FROM PHIEUNHAP pn
        JOIN NHANVIEN nv ON pn.MANV = nv.MANV
        JOIN CHITIETHOADONNHAP cthn ON pn.MAPHIEUNHAP = cthn.MAPHIEUNHAP
        JOIN NGUYENLIEU nl ON cthn.MANGUYENLIEU = nl.MANGUYENLIEU
        JOIN NHACUNGCAP ncc ON cthn.MANCC = ncc.MANCC
        WHERE pn.MAPHIEUNHAP = @MaPN";

			// Khởi tạo SqlDataAdapter và thêm tham số
			SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
			adapter.SelectCommand.Parameters.AddWithValue("@MaPN", MaPN);

			// Tạo DataSet và điền dữ liệu
			DataSet ds = new DataSet();
			adapter.Fill(ds, "DataTablePhieuNhap");

			// Cấu hình ReportViewer
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportPhieuNhap.rdlc";

			ReportDataSource rds = new ReportDataSource("DataSetPhieuNhap", ds.Tables["DataTablePhieuNhap"]);
			this.reportViewer1.LocalReport.DataSources.Clear();
			this.reportViewer1.LocalReport.DataSources.Add(rds);

			// Làm mới ReportViewer
			this.reportViewer1.RefreshReport();

		/*	// Kiểm tra kết nối SQL
			if (sqlCon == null)
			{
				sqlCon = new SqlConnection(strCon);
			}

			// Câu lệnh SQL để lấy dữ liệu phiếu nhập và chi tiết phiếu nhập
			string sql = @"
        SELECT 

            pn.MAPHIEUNHAP, 
            pn.TENPHIEUNHAP, 
            pn.NGAYNHAP, 
            nv.TENNV, 
            nl.TENNGUYENLIEU, 
            cthn.SOLUONG, 
            cthn.DONGIA, 
            cthn.THANHTIEN, 
            ncc.TENNCC 
        FROM PHIEUNHAP pn
        JOIN NHANVIEN nv ON pn.MANV = nv.MANV
        JOIN CHITIETHOADONNHAP cthn ON pn.MAPHIEUNHAP = cthn.MAPHIEUNHAP
        JOIN NGUYENLIEU nl ON cthn.MANGUYENLIEU = nl.MANGUYENLIEU
        JOIN NHACUNGCAP ncc ON cthn.MANCC = ncc.MANCC
        WHERE pn.MAPHIEUNHAP = @MaPN";

			// Khởi tạo SqlDataAdapter và thêm tham số
			SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
			adapter.SelectCommand.Parameters.AddWithValue("@MaPN", MaPN);

			// Tạo DataSet và điền dữ liệu cho bảng chính
			DataSet ds = new DataSet();
			adapter.Fill(ds, "DataTablePhieuNhap");

			// Truy vấn riêng để lấy tên nhân viên và mã phiếu nhập duy nhất
			string sqlHeader = @"
        SELECT TOP 1 
            pn.MAPHIEUNHAP, 
            nv.TENNV 
        FROM PHIEUNHAP pn
        JOIN NHANVIEN nv ON pn.MANV = nv.MANV
        WHERE pn.MAPHIEUNHAP = @MaPN";

			SqlDataAdapter headerAdapter = new SqlDataAdapter(sqlHeader, sqlCon);
			headerAdapter.SelectCommand.Parameters.AddWithValue("@MaPN", MaPN);

			// Điền dữ liệu cho bảng Header
			DataTable headerTable = new DataTable();
			headerAdapter.Fill(headerTable);

			// Cấu hình ReportViewer
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportPhieuNhap.rdlc";

			// Gán dữ liệu vào ReportViewer
			ReportDataSource rdsMain = new ReportDataSource("DataSetPhieuNhap", ds.Tables["DataTablePhieuNhap"]);
			ReportDataSource rdsHeader = new ReportDataSource("DataSetHeader", headerTable);

			this.reportViewer1.LocalReport.DataSources.Clear();
			this.reportViewer1.LocalReport.DataSources.Add(rdsMain);
			this.reportViewer1.LocalReport.DataSources.Add(rdsHeader);

			// Làm mới ReportViewer
			this.reportViewer1.RefreshReport();*/

		}
	
    }
}
