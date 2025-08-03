using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
//Thư viện excel

using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Globalization;
using System.Net.NetworkInformation;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmNguyenlieu : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();
		public frmNguyenlieu()
		{
			InitializeComponent();
		}//---------------------------------------HÀM CƠ BẢN---------------------------------------

		
		private void frmNguyenlieu_Load(object sender, EventArgs e)
		{
			txtMaNL.Text = TangMa();
			txtMaNL.Enabled = false;
			ketnoicsdl();
			loaddulieulenluoi();
			dinhdangluoi();

			loadcombobox1(cmbMakho);
		}
		private void ketnoicsdl()
		{
			try
			{
				con = new SqlConnection(chuoiketnoi);//khởi tạo một đối tượng kết nối đến cơ sở dữ liệu SQL Server
				con.Open();//con: sqlconnection chức năng mở kết nối csdl cho phép truy cập vô
				MessageBox.Show("Success");
			}
			catch
			{
				MessageBox.Show("Fall");
			}
		}

		//hàm tải(load) dữ liệu lên lưới 
		private void loaddulieulenluoi()
		{  //datatable là 1 phạm vi nhỏ của dataset

			//String sql = "SELECT *FROM NGUYENLIEU";
			string sql = "SELECT MANGUYENLIEU,TENNGUYENLIEU,GIANHAP,SOLUONG,HANSD,DONVI,TRANGTHAI,GHICHU,MAKHO FROM NGUYENLIEU ";

			SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
			DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
			da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
			dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview

		}
		//------------------------------------------------------------------------------

		//---------------------------------------HÀM KHAI BÁO---------------------------------------
		//hàm định dạng lưới 
		private void dinhdangluoi()
		{
			dataGridView1.Columns[0].HeaderText = "Mã nguyên liệu";
			dataGridView1.Columns[0].Width = 90;
			dataGridView1.Columns[1].HeaderText = "Tên nguyên liệu";
			dataGridView1.Columns[1].Width = 110;
			dataGridView1.Columns[2].HeaderText = "Giá Nhập";
			dataGridView1.Columns[2].Width = 70;
			dataGridView1.Columns[3].HeaderText = "Số lượng";
			dataGridView1.Columns[3].Width = 50;
			dataGridView1.Columns[4].HeaderText = "Ngày Hết Hạn Sử Dụng";
			dataGridView1.Columns[4].Width = 130;
			dataGridView1.Columns[5].HeaderText = "Đơn vị";
			dataGridView1.Columns[5].Width = 70;
			dataGridView1.Columns[6].HeaderText = "Trạng Thái";
			dataGridView1.Columns[6].Width = 130;
			dataGridView1.Columns[7].HeaderText = "Ghi chú";
			dataGridView1.Columns[7].Width = 130;
			dataGridView1.Columns[8].HeaderText = "Kho";
			dataGridView1.Columns[8].Width = 100;
		
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try { 
				// Kiểm tra nếu người dùng click vào hàng tiêu đề
				if (e.RowIndex == -1)
				{
					// Bỏ qua thao tác nếu người dùng click vào hàng tiêu đề
					return;
				}

				// Kiểm tra nếu hàng không có dữ liệu
				if (dataGridView1.Rows[e.RowIndex].Cells[0].Value == null || string.IsNullOrEmpty(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString()))
				//Giá trị của ô đầu tiên trong hàng hiện tại là null.
				//Giá trị của ô đầu tiên trong hàng hiện tại là một chuỗi rỗng.
				{
					txtMaNL.Text = TangMa();
					txtTenNL.Text = "";


					return;
				}

				//Nếu e.RowIndex nằm trong phạm vi hợp lệ, tiếp tục các bước kiểm tra và lấy dữ liệu.
				if (e.RowIndex >= 0) //lệnh này tránh người dùng click sai làm chạy vào code
				{

					txtMaNL.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
					//giải thích c2: lấy dữ liệu từ lưới từ hàng ngang ở hàng con trỏ chuột nhấp vào và ô của thứ 0

					txtTenNL.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
					txtGia.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
					txtSoluong.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
					dtpHanSD.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
					txtDonvi.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
					cmbTrangThai.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
					txtGhichu.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
					cmbMakho.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
				
				}
			}
			catch
			{
				MessageBox.Show("Không load được dữ liệu");
			}

}

		private string TangMa()
		{
			// Chuỗi SQL để lấy mã MaLop lớn nhất từ bảng LOP theo định dạng "Lxxx"
			string sql = "SELECT TOP 1 MANGUYENLIEU FROM NGUYENLIEU " +
						 "WHERE MANGUYENLIEU LIKE 'NL%' " +
						 "ORDER BY MANGUYENLIEU DESC";

			// Tạo kết nối với cơ sở dữ liệu
			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMaLop = result.ToString();

					// Kiểm tra định dạng của MaLop
					if (maxMaLop.StartsWith("NL") && int.TryParse(maxMaLop.Substring(2), out int maxNumber))
					{
						// Tăng giá trị số của MaLop lên 1
						maxNumber += 1;
						return "NL" + maxNumber.ToString("D3");
					}
					else
					{
						// Nếu định dạng không phù hợp, trả về "L001"
						return "NL001";
					}
				}
				else
				{
					// Nếu không có MaLop nào trong cơ sở dữ liệu, trả về "L001"
					return "NL001";
				}
			}
		}

		//------------------------------------------------------------------------------
		//---------------------------------------LOAD COMBOBOX---------------------------------------
		//hàm load combobox lên vùng nhập liệu
		private void loadcombobox1(ComboBox cmb)
		{
			try
			{
				
				String sql = "SELECT * FROM KHO";
				
				// Tạo SqlDataAdapter để thực hiện truy vấn SQL
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				// Tạo DataTable để lưu dữ liệu
				DataTable dt = new DataTable();
				// Đổ dữ liệu vào DataTable từ SqlDataAdapter
				da.Fill(dt);

				// Gán DataTable làm nguồn dữ liệu cho ComboBox
				cmb.DataSource = dt;
				// Thiết lập cột dữ liệu sẽ được hiển thị trong ComboBox
				cmb.DisplayMember = dt.Columns["TENKHO"].ToString();
				// Thiết lập cột dữ liệu chứa giá trị của ComboBox
				cmb.ValueMember = dt.Columns["MAKHO"].ToString();
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng KHO");
			}

		}


		private void btnThem_Click(object sender, EventArgs e)
		{
		try
		{
			string Ma = TangMa();
			string Ten = txtTenNL.Text.Trim();
			string Gia = txtGia.Text.Trim();
			string Soluong = txtSoluong.Text.Trim();
			string HanSD = dtpHanSD.Text.Trim(); // Sử dụng Text để lấy giá trị dạng chuỗi
			string Donvi = txtDonvi.Text.Trim();
			//string Trangthai = cmbTrangThai.SelectedItem.ToString().Trim();
			string Trangthai = cmbTrangThai.SelectedItem != null ? cmbTrangThai.SelectedItem.ToString().Trim() : null; // Cho phép rỗng

			string Ghichu = txtGhichu.Text.Trim();
			
			string Makho = cmbMakho.SelectedValue.ToString().Trim();		

			errorProvider1.Clear();
			if (txtMaNL.Text == "")
			{
				errorProvider1.SetError(txtMaNL, "Mã nguyên liệu không được trống");
				MessageBox.Show("Mã nguyên liệu không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaNL.Focus();
				return;
			}

			errorProvider1.Clear();
			if (txtTenNL.Text == "")
			{
				errorProvider1.SetError(txtTenNL, "Tên nguyên liệu không được trống");
				MessageBox.Show("Tên nguyên liệu không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenNL.Focus();
				return;
			}



				errorProvider1.Clear();
				// Kiểm tra Số lượng
				int SL;
				if (txtSoluong.Text == "" || !int.TryParse(txtSoluong.Text, out SL) || SL < 0)
				{
					errorProvider1.SetError(txtSoluong, "Số lượng phải là số nguyên hợp lệ và không được âm");
					MessageBox.Show("Số lượng phải là số nguyên hợp lệ và không được âm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtSoluong.Focus();
					return;
				}

				errorProvider1.Clear();
				// Kiểm tra Giá
				float giaNhap;
				if (txtGia.Text == "" || !float.TryParse(txtGia.Text, out giaNhap) || giaNhap < 0)
				{
					errorProvider1.SetError(txtGia, "Giá nhập phải là số thực hợp lệ và không được âm");
					MessageBox.Show("Giá nhập phải là số thực hợp lệ và không được âm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtGia.Focus();
					return;
				}

				errorProvider1.Clear();
				// Kiểm tra hạn sử dụng (chuyển đổi chuỗi sang DateTime)
				DateTime hanSDDate;
				if (!DateTime.TryParse(HanSD, out hanSDDate))
				{
					errorProvider1.SetError(dtpHanSD, "Hạn sử dụng không hợp lệ");
					MessageBox.Show("Hạn sử dụng không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					dtpHanSD.Focus();
					return;
				}
				if (hanSDDate <= DateTime.Now)
				{
					errorProvider1.SetError(dtpHanSD, "Hạn sử dụng phải lớn hơn ngày hiện tại");
					MessageBox.Show("Hạn sử dụng phải lớn hơn ngày hiện tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					dtpHanSD.Focus();
					return;
				}

				//lệnh này thì cho phép null
				/*string sqlthem = "insert into NGUYENLIEU(MANGUYENLIEU,TenNGUYENLIEU,SOLUONG,DONVI,MAKHO) " +
					"values('" + Ma+ "',N'" + Ten + "','" + Soluong + "',N'" + Donvi + "','" + Makho + "')";*/

				//string trangThaiSql = string.IsNullOrWhiteSpace(Trangthai) ? "NULL" : "N'" + Trangthai + "'";

				string sqlthem = "insert into NGUYENLIEU(MANGUYENLIEU,TENNGUYENLIEU,GIANHAP,SOLUONG,HANSD,DONVI,TRANGTHAI,GHICHU,MAKHO) " +
				"values('" + Ma + "',N'" + Ten + "','" + Gia + "','" + Soluong + "','" + HanSD + "','" + Donvi + "',N'" + Trangthai + "','" + Ghichu + "','" + Makho + "')";
			
				//Lệnh này tạo một đối tượng SqlCommand mới với câu lệnh SQL(sqlthem) và kết nối cơ sở dữ liệu(con).
				SqlCommand command = new SqlCommand(sqlthem, con);
				//Thực thi câu lệnh SQL và trả về số hàng bị ảnh hưởng
				command.ExecuteNonQuery();
				MessageBox.Show("Thêm thành công");
				loaddulieulenluoi();

				txtMaNL.Text = TangMa();// Tạo mã lớp mới
			}
			catch
			{
				MessageBox.Show("Thêm thất bại");
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			try
			{
				string Ma = txtMaNL.Text.Trim();
			string Ten = txtTenNL.Text.Trim();
			string Gia = txtGia.Text.Trim();
			string Soluong = txtSoluong.Text.Trim();
			string HanSD = dtpHanSD.Text.Trim(); // Sử dụng Text để lấy giá trị dạng chuỗi
			string Donvi = txtDonvi.Text.Trim();
			string Trangthai = cmbTrangThai.SelectedItem != null ? cmbTrangThai.SelectedItem.ToString().Trim() : null; // Cho phép rỗng
			string Ghichu = txtGhichu.Text.Trim();

			string Makho = cmbMakho.SelectedValue.ToString().Trim();

				errorProvider1.Clear();
				if (txtMaNL.Text == "")
				{
					errorProvider1.SetError(txtMaNL, "Mã nguyên liệu không được trống");
					MessageBox.Show("Mã nguyên liệu không được trống", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtMaNL.Focus();
					return;
				}

				errorProvider1.Clear();
				if (txtTenNL.Text == "")
				{
					errorProvider1.SetError(txtTenNL, "Tên nguyên liệu không được trống");
					MessageBox.Show("Tên nguyên liệu không được trống", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtTenNL.Focus();
					return;
				}



				errorProvider1.Clear();
				// Kiểm tra Số lượng
				int SL;
				if (txtSoluong.Text == "" || !int.TryParse(txtSoluong.Text, out SL) || SL < 0)
				{
					errorProvider1.SetError(txtSoluong, "Số lượng phải là số nguyên hợp lệ và không được âm");
					MessageBox.Show("Số lượng phải là số nguyên hợp lệ và không được âm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtSoluong.Focus();
					return;
				}

				errorProvider1.Clear();
				// Kiểm tra Giá
				float giaNhap;
				if (txtGia.Text == "" || !float.TryParse(txtGia.Text, out giaNhap) || giaNhap < 0)
				{
					errorProvider1.SetError(txtGia, "Giá nhập phải là số thực hợp lệ và không được âm");
					MessageBox.Show("Giá nhập phải là số thực hợp lệ và không được âm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtGia.Focus();
					return;
				}

				//string Trangthai = cmbTrangThai.SelectedItem.ToString().Trim();
				/*string sqlsua = "UPDATE NGUYENLIEU SET TENNGUYENLIEU=N'" + Ten + "',SOLUONG='" + Soluong + "',DONVI=N'" + Donvi + "',MAKHO='" + Makho + "' " +
				"WHERE MANGUYENLIEU='" + Ma + "'";*/

				// Kiểm tra trạng thái và chuẩn bị phần giá trị của cột TRANGTHAI
				//string trangThaiSql = string.IsNullOrWhiteSpace(Trangthai) ? "NULL" : "N'" + Trangthai + "'";


				string sqlsua = "UPDATE NGUYENLIEU SET " +
				"TENNGUYENLIEU=N'" + Ten + "', " +
				"GIANHAP=" + Gia + ", " +
				"SOLUONG=" + Soluong + ", " +
				"HANSD='" + HanSD + "', " +
				"DONVI=N'" + Donvi + "', " +
				"TRANGTHAI=N'" + Trangthai + "', " +
				"GHICHU=N'" + Ghichu + "', " +
				"MAKHO='" + Makho + "' " +
				"WHERE MANGUYENLIEU='" + Ma + "'";


			
				SqlCommand command = new SqlCommand(sqlsua, con);
				command.ExecuteNonQuery();
				MessageBox.Show("Sửa thành công");
				loaddulieulenluoi();
			}
			catch
			{
				MessageBox.Show("Sửa thất bại");
				txtMaNL.Focus();
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string Ma = txtMaNL.Text.Trim();

			string sqlxoa = "DELETE NGUYENLIEU WHERE MANGUYENLIEU='" + Ma + "'";
			if (dataGridView1.Rows.Count == 0)
			{
				return;
			}
			DialogResult dr = MessageBox.Show(" Có chắc chắn xóa nguyên liệu này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				try
				{
					SqlCommand command = new SqlCommand(sqlxoa, con);
					command.ExecuteNonQuery();
					MessageBox.Show("Xóa thành công");
					loaddulieulenluoi();
				}
				catch
				{
					MessageBox.Show("Xóa thất bại");
				}
			}
			else
				return;
		}

		private void btnLammoi_Click(object sender, EventArgs e)
		{
			loaddulieulenluoi();
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}



		private void btnTimkiem_Click(object sender, EventArgs e)
		{
			try
			{
				string ten = txtTimten.Text.Trim();

				String sql = "SELECT MANGUYENLIEU,TENNGUYENLIEU,GIANHAP,SOLUONG,HANSD,DONVI,TRANGTHAI,GHICHU,MAKHO FROM NGUYENLIEU "+
				" WHERE TENNGUYENLIEU like N'%" + ten + "%'";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
				DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
				da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
				dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview
			}
			catch
			{
				MessageBox.Show("Không tìm thấy");
			}
		}

		private void txtTimten_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				string ten = txtTimten.Text.Trim();

				/*String sql = "SELECT *FROM NGUYENLIEU" +
							" WHERE TENNGUYENLIEU like N'%" + ten + "%'";*/
				String sql = "SELECT MANGUYENLIEU,TENNGUYENLIEU,GIANHAP,SOLUONG,HANSD,DONVI,TRANGTHAI,GHICHU,MAKHO FROM NGUYENLIEU " +
				" WHERE TENNGUYENLIEU like N'%" + ten + "%'";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
				DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
				da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
				dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview
			}
			catch
			{
				MessageBox.Show("Không tìm thấy");
			}
		}

		private void btnIn_Click(object sender, EventArgs e)
		{
			InNguyenLieu inNguyenLieu = new InNguyenLieu();
			inNguyenLieu.ShowDialog();
		}

		//------------------------------------------------------------------------------
		//hàm xuất dữ liệu từ datagriview sang excel
		private void ExportExcel(string path)
		{
			Excel.Application application = new Excel.Application(); //Tạo một đối tượng Excel.Application mới để tương tác với Excel.
			application.Application.Workbooks.Add(Type.Missing);//Thêm một workbook mới vào ứng dụng Excel.

			// Add column headers
			for (int i = 0; i < dataGridView1.Columns.Count; i++)//Vòng lặp này chạy qua tất cả các cột trong dataGridView1.
			{
				application.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;// Đặt tiêu đề cột từ dataGridView1 vào hàng đầu tiên của sheet Excel.
			}

			// Add rows
			for (int i = 0; i < dataGridView1.Rows.Count; i++)//Vòng lặp này chạy qua tất cả các hàng trong dataGridView1.
			{
				for (int j = 0; j < dataGridView1.Columns.Count; j++)// Vòng lặp bên trong này chạy qua tất cả các cột của mỗi hàng.
				{
					application.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value?.ToString();//Đặt giá trị từ dataGridView1 vào các ô tương ứng trong sheet Excel. Sử dụng ?.ToString() để đảm bảo không gặp lỗi khi giá trị là null.
				}
			}

			application.Columns.AutoFit();//Tự động điều chỉnh độ rộng của các cột để phù hợp với nội dung.
			application.ActiveWorkbook.SaveCopyAs(path);//Lưu workbook vào đường dẫn được chỉ định.
			application.ActiveWorkbook.Saved = true;//Đánh dấu workbook là đã được lưu để tránh thông báo hỏi người dùng có muốn lưu thay đổi khi đóng Excel.
			application.Quit();//Đóng ứng dụng Excel.
		}

		private void btnExport_Click(object sender, EventArgs e)
		{

			SaveFileDialog saveFileDialog = new SaveFileDialog();//Tạo một đối tượng SaveFileDialog mới để cho phép người dùng chọn đường dẫn và tên file để lưu.
			saveFileDialog.Title = "Export Excel";//Đặt tiêu đề cho hộp thoại lưu file.
			saveFileDialog.Filter = "Excel (*.xlsx)|*.xlsx|Excel 2003 (*.xls)|*.xls";//Đặt bộ lọc cho hộp thoại lưu file, cho phép người dùng chọn giữa định dạng .xlsx và .xls.

			if (saveFileDialog.ShowDialog() == DialogResult.OK)//Hiển thị hộp thoại lưu file và kiểm tra nếu người dùng nhấn nút "OK".
			{
				try
				{
					ExportExcel(saveFileDialog.FileName);// Gọi hàm ExportExcel với đường dẫn file mà người dùng đã chọn.
					MessageBox.Show("Xuất file thành công!");
				}
				catch (Exception ex)
				{
					MessageBox.Show("Xuất file không thành công!\n" + ex.Message);
				}
			}
		}


		//------------------------------------------------------------------------------
		private void btnInport_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();//Tạo một đối tượng OpenFileDialog mới để cho phép người dùng chọn file Excel.
			openFileDialog.Title = "Import Excel";//Đặt tiêu đề cho hộp thoại mở file.
			openFileDialog.Filter = "Excel (*.xlsx)|*.xlsx|Excel 2003 (*.xls)|*.xls";//Đặt bộ lọc cho hộp thoại mở file, cho phép người dùng chọn giữa định dạng .xlsx và .xls.

			if (openFileDialog.ShowDialog() == DialogResult.OK)//Hiển thị hộp thoại mở file và kiểm tra nếu người dùng nhấn nút "OK".
			{
				try
				{
					ImportExcel(openFileDialog.FileName);//Gọi hàm ImportExcel với đường dẫn file mà người dùng đã chọn.
					MessageBox.Show("Nhập file thành công!");
				}
				catch (Exception ex)
				{
					MessageBox.Show("Nhập file không thành công!\n" + ex.Message);
				}
			}
		}

		
		private void ImportExcel(string path)
		{
			string connectionString = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

			using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(path)))//Mở file Excel từ đường dẫn được cung cấp (path) và tạo một ExcelPackage mới.
			{
				ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[0];//Lấy sheet đầu tiên trong workbook Excel.
				DataTable newDataTable = new DataTable();// Tạo một DataTable mới để lưu dữ liệu từ Excel.

				// Thêm tất cả các cột vào DataTable
				for (int i = excelWorksheet.Dimension.Start.Column; i <= excelWorksheet.Dimension.End.Column; i++)//Vòng lặp qua tất cả các cột trong sheet Excel.
				{
					newDataTable.Columns.Add(excelWorksheet.Cells[1, i].Value.ToString());//Thêm các tiêu đề cột từ hàng đầu tiên của sheet Excel vào DataTable.
				}

				// Thêm hàng vào DataTable
				for (int i = excelWorksheet.Dimension.Start.Row + 1; i <= excelWorksheet.Dimension.End.Row; i++)//Vòng lặp qua tất cả các hàng, bắt đầu từ hàng thứ 2 (bỏ qua tiêu đề cột).
				{
					List<string> listRow = new List<string>();//Tạo một danh sách để lưu dữ liệu của một hàng.
					for (int j = excelWorksheet.Dimension.Start.Column; j <= excelWorksheet.Dimension.End.Column; j++)//Vòng lặp qua tất cả các cột trong một hàng.
					{
						var cellValue = excelWorksheet.Cells[i, j]?.Value?.ToString() ?? string.Empty;//Lấy giá trị của ô hiện tại, nếu giá trị là null, sử dụng chuỗi rỗng.
						listRow.Add(cellValue);//Thêm giá trị ô vào danh sách listRow.
					}
					newDataTable.Rows.Add(listRow.ToArray());
				}

				// Hợp nhất dữ liệu mới với dữ liệu hiện có trong DataGridView
				DataTable currentDataTable = (DataTable)dataGridView1.DataSource;// Lấy DataTable hiện tại từ dataGridView1.
				if (currentDataTable != null)//Kiểm tra nếu dataGridView1 đã có dữ liệu.
				{
					foreach (DataRow row in newDataTable.Rows)// Vòng lặp qua tất cả các hàng trong newDataTable.
					{
						currentDataTable.ImportRow(row);//Nhập từng hàng từ newDataTable vào currentDataTable.
					}
				}
				else
				{
					currentDataTable = newDataTable;//Nếu dataGridView1 không có dữ liệu, gán newDataTable cho currentDataTable.
				}

				dataGridView1.DataSource = currentDataTable;//Cập nhật dataGridView1 với currentDataTable.

				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();
					foreach (DataRow row in newDataTable.Rows)
					{

						try
						{
							string Ma = TangMa();
							string Ten = row[1].ToString();
							string Gia = row[2].ToString();
							string Soluong = row[3].ToString();

							//string HanSD = dtpHanSD.Text.Trim(); // Sử dụng Text để lấy giá trị dạng chuỗi
							string HSD = row[4].ToString();
							DateTime? HanSD = null;
							// Kiểm tra và chuyển đổi dữ liệu ngày tháng
							if (!string.IsNullOrEmpty(HSD) && DateTime.TryParse(HSD, out DateTime tempNgay))
							{
								HanSD = tempNgay;
							}
							string Donvi = row[5].ToString();
							string Trangthai = row[6].ToString();

							string Ghichu = row[7].ToString();

							string Makho = row[8].ToString();



							//lệnh này thì cho phép null
							/*string sqlthem = "insert into NGUYENLIEU(MANGUYENLIEU,TenNGUYENLIEU,SOLUONG,DONVI,MAKHO) " +
								"values('" + Ma+ "',N'" + Ten + "','" + Soluong + "',N'" + Donvi + "','" + Makho + "')";*/


							if (!string.IsNullOrEmpty(Ma) && !string.IsNullOrEmpty(Ten))
							{
								string sqlInsert = "insert into NGUYENLIEU(MANGUYENLIEU,TENNGUYENLIEU,GIANHAP,SOLUONG,HANSD,DONVI,TRANGTHAI,GHICHU,MAKHO) " +
								"values('" + Ma + "',N'" + Ten + "','" + Gia + "','" + Soluong + "','" + HanSD + "','" + Donvi + "',N'" + Trangthai + "','" + Ghichu + "','" + Makho + "')";


								SqlCommand command = new SqlCommand(sqlInsert, conn);
								command.ExecuteNonQuery();

								loaddulieulenluoi();

								txtMaNL.Text = TangMa();
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show($"Thêm nguyên liệu thất bại: {ex.Message}");
						}
					}
				}
			}
		}

		//------------------------------------------------------------------------------



	}
}
