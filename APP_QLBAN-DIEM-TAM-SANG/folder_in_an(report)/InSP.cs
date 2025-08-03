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
	public partial class InSP : Form
	{
		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection sqlCon = null;
		public InSP()
		{
			InitializeComponent();
		}

		private void InSP_Load(object sender, EventArgs e)
		{
			
			
				// Kiểm tra kết nối SQL
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				// Câu lệnh SQL để lấy dữ liệu
				string sql = "SELECT * FROM SANPHAM S,DANHMUC D,KHUYENMAI K WHERE S.MAKM=K.MAKM AND S.MADANHMUC=D.MADANHMUC";


				// Tạo SqlDataAdapter để thực hiện truy vấn và điền dữ liệu vào DataSet
				SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
				DataSet ds = new DataSet();
				adapter.Fill(ds, "SANPHAM");

				// Cấu hình ReportViewer
				this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportSP.rdlc";

				// Tạo ReportDataSource và gán dữ liệu từ DataSet
				ReportDataSource rds = new ReportDataSource("DataSetSP", ds.Tables["SANPHAM"]);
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
