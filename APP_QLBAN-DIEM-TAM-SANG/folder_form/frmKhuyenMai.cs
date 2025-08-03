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
//Thư viện excel
using System.IO;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Globalization;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmKhuyenMai : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();
		public frmKhuyenMai()
		{
			InitializeComponent();
		}
		private void frmKhuyenMai_Load(object sender, EventArgs e)
		{
			txtMaKM.Text = TangMa();
			txtMaKM.Enabled = false;
			ketnoicsdl();
			loaddulieulenluoi();
			dinhdangluoi();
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

			String sql = "SELECT *FROM KHUYENMAI";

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
			dataGridView1.Columns[0].HeaderText = "Mã khuyến mãi";
			dataGridView1.Columns[0].Width = 110;
			dataGridView1.Columns[1].HeaderText = "Tên khuyến mãi";
			dataGridView1.Columns[1].Width = 130;
			dataGridView1.Columns[2].HeaderText = "Ngày bắt đầu";
			dataGridView1.Columns[2].Width = 130;
		
			dataGridView1.Columns[3].HeaderText = "% Giảm giá";
			dataGridView1.Columns[3].Width = 100;
			
		}
		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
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
				txtMaKM.Text = TangMa();
				txtTenKM.Text = "";


				return;
			}

			//Nếu e.RowIndex nằm trong phạm vi hợp lệ, tiếp tục các bước kiểm tra và lấy dữ liệu.
			if (e.RowIndex >= 0) //lệnh này tránh người dùng click sai làm chạy vào code
			{

				txtMaKM.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
				//giải thích c2: lấy dữ liệu từ lưới từ hàng ngang ở hàng con trỏ chuột nhấp vào và ô của thứ 0

				txtTenKM.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
				dtpNgaybatdau.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
				txtGiamgia.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
				
			}
		}
		private string TangMa()
		{
			// Chuỗi SQL để lấy mã MaLop lớn nhất từ bảng LOP theo định dạng "Lxxx"
			string sql = "SELECT TOP 1 MAKM FROM KHUYENMAI " +
						 "WHERE MAKM LIKE 'KM%' " +
						 "ORDER BY MAKM DESC";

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
					if (maxMaLop.StartsWith("KM") && int.TryParse(maxMaLop.Substring(2), out int maxNumber))
					{
						// Tăng giá trị số của MaLop lên 1
						maxNumber += 1;
						return "KM" + maxNumber.ToString("D3");
					}
					else
					{
						// Nếu định dạng không phù hợp, trả về "L001"
						return "KM001";
					}
				}
				else
				{
					// Nếu không có MaLop nào trong cơ sở dữ liệu, trả về "L001"
					return "KM001";
				}
			}
		}

		//------------------------------------------------------------------------------

		//---------------------------------------5 NÚT CƠ BẢN---------------------------------------
		private void btnThem_Click(object sender, EventArgs e)
		{
			string Ma = TangMa();
			string Ten = txtTenKM.Text.Trim();
			string Ngaybatdau = dtpNgaybatdau.Text;
			string Giamgia = txtGiamgia.Text.Trim();


			

			errorProvider1.Clear();
			if (txtMaKM.Text == "")
			{
				errorProvider1.SetError(txtMaKM, "Mã khuyến mãi không được trống");
				MessageBox.Show("Mã khuyến mãi không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaKM.Focus();
				return;
			}

			errorProvider1.Clear();
			if (txtTenKM.Text == "")
			{
				errorProvider1.SetError(txtTenKM, "Tên khuyến mãi không được trống");
				MessageBox.Show("Tên khuyến mãi không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenKM.Focus();
				return;
			}

			/*float gg;
			if (txtGiamgia.Text != "" && float.TryParse(txtGiamgia.Text, out gg) == false)
			{
				errorProvider1.SetError(txtGiamgia, "sai định dạng");
			}*/
			// Kiểm tra định dạng và phạm vi giá trị của Giamgia

			errorProvider1.Clear();
			float gg;
			if (string.IsNullOrWhiteSpace(txtGiamgia.Text) || !float.TryParse(txtGiamgia.Text, out gg))
			{
				errorProvider1.SetError(txtGiamgia, "Giảm giá phải là số hợp lệ");
				MessageBox.Show("Giảm giá phải là số hợp lệ", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGiamgia.Focus();
				return;
			}

			errorProvider1.Clear();
			// Xử lý giá trị giảm giá
			if (gg >= 1 && gg <= 99.9f)
			{
				gg = gg * 0.01f; // Quy đổi thành phần trăm
			}
			else if (gg < 0.01f || gg > 0.99f)
			{
				errorProvider1.SetError(txtGiamgia, "Giảm giá phải nằm trong khoảng 0.01 đến 0.99 hoặc 1 đến 99.9");
				MessageBox.Show("Giảm giá phải nằm trong khoảng 0.01 đến 0.99 hoặc 1 đến 99.9", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGiamgia.Focus();
				return;
			}

			//lệnh này thì cho phép null
			string sqlthem = "insert into KHUYENMAI(MAKM,TENKM,NGAYBATDAU,GIAMGIA) " +
				"values('" + Ma + "',N'" + Ten + "','" + Ngaybatdau + "','" + gg + "')";

			try
			{
				//Lệnh này tạo một đối tượng SqlCommand mới với câu lệnh SQL(sqlthem) và kết nối cơ sở dữ liệu(con).
				SqlCommand command = new SqlCommand(sqlthem, con);
				//Thực thi câu lệnh SQL và trả về số hàng bị ảnh hưởng
				command.ExecuteNonQuery();
				MessageBox.Show("Thêm thành công");
				loaddulieulenluoi();

				txtMaKM.Text = TangMa();// Tạo mã lớp mới
			}
			catch
			{
				MessageBox.Show("Thêm thất bại");
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			string Ma = txtMaKM.Text.Trim();
			string Ten = txtTenKM.Text.Trim();
			string Ngaybatdau = dtpNgaybatdau.Text;
			string Giamgia = txtGiamgia.Text.Trim();


			errorProvider1.Clear();
			if (txtMaKM.Text == "")
			{
				errorProvider1.SetError(txtMaKM, "Mã khuyến mãi không được trống");
				MessageBox.Show("Mã khuyến mãi không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaKM.Focus();
				return;
			}

			errorProvider1.Clear();
			if (txtTenKM.Text == "")
			{
				errorProvider1.SetError(txtTenKM, "Tên khuyến mãi không được trống");
				MessageBox.Show("Tên khuyến mãi không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenKM.Focus();
				return;
			}

			/*float gg;
			if (txtGiamgia.Text != "" && float.TryParse(txtGiamgia.Text, out gg) == false)
			{
				errorProvider1.SetError(txtGiamgia, "sai định dạng");
			}*/
			// Kiểm tra định dạng và phạm vi giá trị của Giamgia

			errorProvider1.Clear();
			float gg;
			if (string.IsNullOrWhiteSpace(txtGiamgia.Text) || !float.TryParse(txtGiamgia.Text, out gg))
			{
				errorProvider1.SetError(txtGiamgia, "Giảm giá phải là số hợp lệ");
				MessageBox.Show("Giảm giá phải là số hợp lệ", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGiamgia.Focus();
				return;
			}

			errorProvider1.Clear();
			// Xử lý giá trị giảm giá
			if (gg >= 1 && gg <= 99.9f)
			{
				gg = gg * 0.01f; // Quy đổi thành phần trăm
			}
			else if (gg < 0.01f || gg > 0.99f)
			{
				errorProvider1.SetError(txtGiamgia, "Giảm giá phải nằm trong khoảng 0.01 đến 0.99 hoặc 1 đến 99.9");
				MessageBox.Show("Giảm giá phải nằm trong khoảng 0.01 đến 0.99 hoặc 1 đến 99.9", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGiamgia.Focus();
				return;
			}

			string sqlsua = "UPDATE KHUYENMAI SET TENKM=N'" + Ten + "',Ngaybatdau='" + Ngaybatdau + "',Giamgia='" + gg + "' " +
			"WHERE MAKM='" + Ma + "'";

			try
			{
				SqlCommand command = new SqlCommand(sqlsua, con);
				command.ExecuteNonQuery();
				MessageBox.Show("Sửa thành công");
				loaddulieulenluoi();
			}
			catch
			{
				MessageBox.Show("Sửa thất bại");
				txtMaKM.Focus();
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string Ma = txtMaKM.Text.Trim();


			string sqlxoa = "DELETE KHUYENMAI WHERE MAKM='" + Ma + "'";
			if (dataGridView1.Rows.Count == 0)
			{
				return;
			}
			DialogResult dr = MessageBox.Show(" Có chắc chắn xóa khuyến mãi này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

				String sql = "SELECT *FROM KHUYENMAI" +
							" WHERE TENKM like N'%" + ten + "%'";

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

				String sql = "SELECT *FROM KHUYENMAI" +
							" WHERE TENKM like N'%" + ten + "%'";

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
			InKhuyenMai inKhuyenMai = new InKhuyenMai();
			inKhuyenMai.ShowDialog();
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
						string MaKM = TangMa(); // Hàm tự động tạo mã khuyến mãi.
						string TenKM = row[1].ToString();

						//DateTime NgayBatDau = DateTime.Parse(row[2].ToString());
					
						//float GiamGia = float.Parse(row[3].ToString());

						string ngaySinhStr = row[2]?.ToString().Trim();
						DateTime? NgayBatDau = null;
						// Kiểm tra và chuyển đổi dữ liệu ngày tháng
						if (!string.IsNullOrEmpty(ngaySinhStr) && DateTime.TryParse(ngaySinhStr, out DateTime tempNgay))
						{
							NgayBatDau = tempNgay; //lấy NgayBatDau lưu vào csdl
							}

						string Gia = row[3]?.ToString().Trim();
						// Kiểm tra và xử lý số điện thoại
						int GiamGia = 0;
						if (!string.IsNullOrEmpty(Gia) && int.TryParse(Gia, out int tempGia))
						{
								GiamGia = tempGia; //lấy giảm giá lưu vào csdl
						}

						// Chỉ thêm nếu dữ liệu cần thiết tồn tại
						if (!string.IsNullOrEmpty(MaKM) && !string.IsNullOrEmpty(TenKM))
						{
							string sqlInsert = "INSERT INTO KHUYENMAI(MAKM, TENKM, NGAYBATDAU, GIAMGIA) " +
										   "VALUES ('" + MaKM + "', N'" + TenKM + "', '" + NgayBatDau + "', '" + GiamGia + "')";

							
								SqlCommand command = new SqlCommand(sqlInsert, conn);
								command.ExecuteNonQuery();

								loaddulieulenluoi();

								txtMaKM.Text = TangMa();
							}}
						catch (Exception ex)
						{
							MessageBox.Show($"Thêm khuyến mãi thất bại: {ex.Message}");
						}
					}
				}
			}
		}


		//------------------------------------------------------------------------------
	}
}
