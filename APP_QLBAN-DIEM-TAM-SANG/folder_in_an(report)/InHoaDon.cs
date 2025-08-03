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
	public partial class InHoaDon : Form
	{
		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection sqlCon = null;
		
		public InHoaDon()
		{

			
			InitializeComponent();
		}

		private void InHoaDon_Load(object sender, EventArgs e)
		{
			// Kiểm tra kết nối SQL
			if (sqlCon == null)
			{
				sqlCon = new SqlConnection(strCon);
			}

			// Câu lệnh SQL để lấy dữ liệu
			string sql = "SELECT * FROM  order_mon o,HOADON h,BAN b,SANPHAM s " +
				"WHERE h.maban=b.MABAN and o.MASP=s.MASP and h.MAHD=o.MAHD";

		/*	string sql = "SELECT    s.TENMON,    s.GIA,   " +
				"SUM(o.SOLUONG) AS SOLUONG,    " +
				"SUM(s.GIA * o.SOLUONG) AS thanhtien,    h.TONGTIEN " +
				"FROM    HOADON h    " +
				"INNER JOIN BAN b ON h.MABAN = b.MABAN   " +
				"INNER JOIN order_mon o ON h.MAHD = o.MAHD    " +
				"INNER JOIN SANPHAM s ON o.MASP = s.MASP" +
				"GROUP BY     s.TENMON, s.GIA, h.TONGTIEN;";*/

			// Tạo SqlDataAdapter để thực hiện truy vấn và điền dữ liệu vào DataSet
			SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
			DataSet ds = new DataSet();
			adapter.Fill(ds, "DataTable1");

			// Cấu hình ReportViewer
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_reportDemo.ReportHoaDon.rdlc";

			// Tạo ReportDataSource và gán dữ liệu từ DataSet
			ReportDataSource rds = new ReportDataSource("DataSetHD", ds.Tables["DataTable1"]);
			//rds.Name = "DataSetSanPham1";
			//rds.Value = ds.Tables["SANPHAM"];

			// Thêm ReportDataSource vào ReportViewer
			this.reportViewer1.LocalReport.DataSources.Clear();
			this.reportViewer1.LocalReport.DataSources.Add(rds);

			// Làm mới báo cáo


			this.reportViewer1.RefreshReport();
		}
	}
}
