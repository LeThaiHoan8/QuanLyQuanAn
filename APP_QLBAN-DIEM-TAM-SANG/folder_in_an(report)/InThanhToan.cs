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

namespace APP_QLBAN_DIEM_TAM_SANG
{
	public partial class InThanhToan : Form
	{
		

		private string maBan; // Biến lưu mã bàn cục bộ
		//private string tenNV; // Biến lưu mã bàn cục bộ

		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";
		SqlConnection sqlCon = null;

		public InThanhToan(string maBan)
		{
			InitializeComponent();
			this.maBan = maBan; // Gán giá trị cho biến cục bộ
	//		this.tenNV = tenNV;
		}

		private void InThanhToan_Load(object sender, EventArgs e)
		{
			// Kiểm tra kết nối SQL
			if (sqlCon == null)
			{
				sqlCon = new SqlConnection(strCon);
			}

			// Câu lệnh SQL để lấy dữ liệu
			/*string sql = "SELECT DISTINCT s.TENMON, s.GIA, h.TONGTIEN, h.MABAN FROM order_mon o, HOADON h, BAN b, SANPHAM s " +
						 "WHERE o.MASP = s.MASP AND h.MAHD = o.MAHD AND b.MABAN = h.MABAN AND h.MABAN = @maBan and h.TRANGTHAI = N'Chưa thanh toán' ";*/
			string sql = " SELECT  DISTINCT s.TENMON, s.GIA, h.TONGTIEN, h.MABAN,n.TENNV,H.MAHD,O.SOLUONG " +
				"FROM order_mon o, HOADON h, BAN b, SANPHAM s,NHANVIEN n\r\n " +
				"WHERE o.MASP = s.MASP AND h.MAHD = o.MAHD AND b.MABAN = h.MABAN and h.MANV=n.MANV AND h.MABAN =  @maBan and h.TRANGTHAI = N'Chưa thanh toán' ";
			SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
			adapter.SelectCommand.Parameters.AddWithValue("@maBan", maBan); // Sử dụng parameter để tránh SQL Injection
			//adapter.SelectCommand.Parameters.AddWithValue("@manv", maNV);
			DataSet ds = new DataSet();
			adapter.Fill(ds, "DataTable1");

			// Cấu hình ReportViewer
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportThanhToan.rdlc";

			ReportDataSource rds = new ReportDataSource("DataSetThanhToan", ds.Tables["DataTable1"]);
			this.reportViewer1.LocalReport.DataSources.Clear();
			this.reportViewer1.LocalReport.DataSources.Add(rds);

			this.reportViewer1.RefreshReport();

		}
		}
}
