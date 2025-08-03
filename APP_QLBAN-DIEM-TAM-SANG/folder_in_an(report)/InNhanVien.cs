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
	public partial class InNhanVien : Form
	{
		string strCon = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection sqlCon = null;
		public InNhanVien()
		{
			InitializeComponent();
		}

		private void InNhanVien_Load(object sender, EventArgs e)
		{
				try
				{


				// Kiểm tra kết nối SQL
				if (sqlCon == null)
				{
					sqlCon = new SqlConnection(strCon);
				}

				// Câu lệnh SQL để lấy dữ liệu
				string sql = "SELECT n.MANV,n.TENNV,n.NgaySinh,n.GioiTinh,n.DiaChi,n.SoDienThoai,n.Email,n.Chucvu FROM NHANVIEN n";


				// Tạo SqlDataAdapter để thực hiện truy vấn và điền dữ liệu vào DataSet
				SqlDataAdapter adapter = new SqlDataAdapter(sql, sqlCon);
				DataSet ds = new DataSet();
				adapter.Fill(ds, "NHANVIEN");

				// Cấu hình ReportViewer
				this.reportViewer1.LocalReport.ReportEmbeddedResource = "APP_QLBAN_DIEM_TAM_SANG.folder_report.ReportNhanVien.rdlc";

				// Tạo ReportDataSource và gán dữ liệu từ DataSet
				ReportDataSource rds = new ReportDataSource("DataSetNhanVien", ds.Tables["NHANVIEN"]);
			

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
    }
}
