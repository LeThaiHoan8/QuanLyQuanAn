using APP_QLBAN_DIEM_TAM_SANG.folder_in_an_report_;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
//Thư viện excel
using System.IO;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;


namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmPhieuNhap : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();

		private string MaPhieuNhapToEdit = null;
		
	
		private bool isPhieuNhapCreated = false;
		private bool isPrinted = false;


		// Biến toàn cục để lưu mã phiếu, chỉ sinh mã một lần
		//	private string MaHDN;


		public frmPhieuNhap()
		{
			
			InitializeComponent();
		}

		private void frmPhieuNhap_Load(object sender, EventArgs e)
		{
			MaPhieuNhapToEdit = TangMa();
			txtMaPhieu.Enabled = false;
			txtMaPhieu.Text = MaPhieuNhapToEdit;

			ketnoicsdl();
			loaddulieulenluoi();
			dinhdangluoi();

			loadcombobox1(cmbNCC);
			loadcombobox2(cmbNL);
			loadcombobox3(cmbNhanVien);

			lbThanhTien.Enabled = false;


		}

		

		//---------------------------------------HÀM KHAI BÁO---------------------------------------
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
		{

			/*String sql = "select ct.MAPHIEUNHAP,p.TENPHIEUNHAP,p.NGAYNHAP,ncc.TENNCC,nl.TENNGUYENLIEU " +
				" from CHITIETHOADONNHAP ct,NHACUNGCAP ncc,NGUYENLIEU nl,PHIEUNHAP p" +
				" where ct.MANCC=ncc.MANCC and ct.MANGUYENLIEU=nl.MANGUYENLIEU and ct.MAPHIEUNHAP = p.MAPHIEUNHAP";*/
			/*	string sql = "   select ct.MAPHIEUNHAP, p.TENPHIEUNHAP, p.NGAYNHAP, ncc.TENNCC, nl.TENNGUYENLIEU,ct.SOLUONG,ct.DONGIA , ct.THANHTIEN, nv.TENNV" +
					"  from CHITIETHOADONNHAP ct,NHACUNGCAP ncc,NGUYENLIEU nl,PHIEUNHAP p, NhanVien nv" +
					"  where ct.MANCC=ncc.MANCC and ct.MANGUYENLIEU=nl.MANGUYENLIEU and ct.MAPHIEUNHAP = p.MAPHIEUNHAP and nv.Manv=p.MANV";
	*/

			string sql = "   select ct.MAPHIEUNHAP, p.TENPHIEUNHAP, p.NGAYNHAP, ncc.TENNCC, nl.TENNGUYENLIEU,ct.SOLUONG,ct.DONGIA , ct.THANHTIEN, nv.TENNV" +
			"  from CHITIETHOADONNHAP ct,NHACUNGCAP ncc,NGUYENLIEU nl,PHIEUNHAP p, NhanVien nv" +
			"  where ct.MANCC=ncc.MANCC and ct.MANGUYENLIEU=nl.MANGUYENLIEU and ct.MAPHIEUNHAP = p.MAPHIEUNHAP and nv.Manv=p.MANV and ct.MAPHIEUNHAP='"+MaPhieuNhapToEdit+"' ";

			SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
			DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
			da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
			dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview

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
				txtMaPhieu.Text = TangMa();
				txtTenPhieu.Text = "";


				return;
			}

			//Nếu e.RowIndex nằm trong phạm vi hợp lệ, tiếp tục các bước kiểm tra và lấy dữ liệu.
			if (e.RowIndex >= 0) //lệnh này tránh người dùng click sai làm chạy vào code
			{

				txtMaPhieu.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
				//giải thích c2: lấy dữ liệu từ lưới từ hàng ngang ở hàng con trỏ chuột nhấp vào và ô của thứ 0

				txtTenPhieu.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
				//dtpNgay.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
				cmbNCC.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
				cmbNL.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
				txtSoLuong.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
				txtGia.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
				lbThanhTien.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString()+ "\t " + "VNĐ";
				cmbNhanVien.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
			}
		}

		private string TangMa()
		{

			string sql = "SELECT TOP 1 MAPHIEUNHAP FROM PHIEUNHAP " +
						 "WHERE MAPHIEUNHAP LIKE 'P%' " +
						 "ORDER BY MAPHIEUNHAP DESC";


			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMaLop = result.ToString();


					if (maxMaLop.StartsWith("P") && int.TryParse(maxMaLop.Substring(1), out int maxNumber))
					{

						maxNumber += 1;
						return "P" + maxNumber.ToString("D3");
					}
					else
					{

						return "P001";
					}
				}
				else
				{

					return "P001";
				}
			}
		}

	
		//hàm định dạng lưới 
		private void dinhdangluoi()
		{
			dataGridView1.Columns[0].HeaderText = "Mã phiếu nhập";
			dataGridView1.Columns[0].Width = 110;

			dataGridView1.Columns[1].HeaderText = "Tên phiếu nhập";
			dataGridView1.Columns[1].Width = 130;

			dataGridView1.Columns[2].HeaderText = "Ngày lập";
			dataGridView1.Columns[2].Width = 130;

			dataGridView1.Columns[3].HeaderText = "Tên Nhà Cung Cấp";
			dataGridView1.Columns[3].Width = 130;

			dataGridView1.Columns[4].HeaderText = "Nguyên liệu";
			dataGridView1.Columns[4].Width = 130;

			dataGridView1.Columns[5].HeaderText = "Số Lượng";
			dataGridView1.Columns[5].Width = 130;

			dataGridView1.Columns[6].HeaderText = "Đơn Giá Nhập";
			dataGridView1.Columns[6].Width = 130;

			dataGridView1.Columns[7].HeaderText = "Thành Tiền";
			dataGridView1.Columns[7].Width = 130;

			dataGridView1.Columns[8].HeaderText = "Nhân Viên Lập";
			dataGridView1.Columns[8].Width = 130;



		}

		//---------------------------------------LOAD COMBOBOX---------------------------------------
		//hàm load combobox lên vùng nhập liệu
		private void loadcombobox1(ComboBox cmb)
		{
			try
			{
				String sql = "SELECT * FROM NHACUNGCAP";
		
				// Tạo SqlDataAdapter để thực hiện truy vấn SQL
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				// Tạo DataTable để lưu dữ liệu
				DataTable dt = new DataTable();
				// Đổ dữ liệu vào DataTable từ SqlDataAdapter
				da.Fill(dt);

				// Gán DataTable làm nguồn dữ liệu cho ComboBox
				cmb.DataSource = dt;
				// Thiết lập cột dữ liệu sẽ được hiển thị trong ComboBox
				cmb.DisplayMember = dt.Columns["TENNCC"].ToString();
				// Thiết lập cột dữ liệu chứa giá trị của ComboBox
				cmb.ValueMember = dt.Columns["MANCC"].ToString();
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng nhà cung cấp");
			}

		}

		//hàm load combobox lên vùng nhập liệu
		private void loadcombobox2(ComboBox cmb)
		{
			try
			{
					String sql = "SELECT * FROM NGUYENLIEU";
				
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cmb.DataSource = dt;
				cmb.DisplayMember = dt.Columns["TENNGUYENLIEU"].ToString();
				cmb.ValueMember = dt.Columns["MANGUYENLIEU"].ToString();
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng nguyên liệu");
			}

		}

		private void loadcombobox3(ComboBox cmb)
		{
			try
			{
					String sql = "SELECT * FROM NHANVIEN";
				
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cmb.DataSource = dt;
				cmb.DisplayMember = dt.Columns["TENNV"].ToString();
				cmb.ValueMember = dt.Columns["MANV"].ToString();
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng nhân viên");
			}

		}
		//------------------------------------------------------------------------------


		//---------------------------------------THAO TÁC---------------------------------------
		
		private void btnThem_Click(object sender, EventArgs e)
		{
			// Lấy dữ liệu từ giao diện
			string MaPhieuNhap = MaPhieuNhapToEdit;
			string TenPhieuNhap = txtTenPhieu.Text.Trim();
			string MaNV = cmbNhanVien.SelectedValue?.ToString().Trim();

			// Xóa lỗi cũ
			errorProvider1.Clear();

			// Kiểm tra dữ liệu nhập
			if (!isPhieuNhapCreated) // Chỉ thực hiện kiểm tra nếu chưa tạo phiếu nhập
			{
				if (string.IsNullOrEmpty(MaPhieuNhap))
				{
					errorProvider1.SetError(txtMaPhieu, "Mã phiếu nhập không được trống");
					MessageBox.Show("Mã phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtMaPhieu.Focus();
					return;
				}

				if (string.IsNullOrEmpty(TenPhieuNhap))
				{
					errorProvider1.SetError(txtTenPhieu, "Tên phiếu nhập không được trống");
					MessageBox.Show("Tên phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtTenPhieu.Focus();
					return;
				}

				if (string.IsNullOrEmpty(MaNV))
				{
					errorProvider1.SetError(cmbNhanVien, "Nhân viên không được trống");
					MessageBox.Show("Nhân viên nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					cmbNhanVien.Focus();
					return;
				}

				// Câu lệnh SQL thêm vào PHIEUNHAP
				string sqlThemPhieuNhap = @"INSERT INTO PHIEUNHAP (MAPHIEUNHAP, TENPHIEUNHAP, NGAYNHAP, MANV)
                                    VALUES (@MaPhieuNhap, @TenPhieuNhap, @NgayNhap, @MaNV)";
				try
				{
					using (SqlCommand command = new SqlCommand(sqlThemPhieuNhap, con))
					{
						command.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
						command.Parameters.AddWithValue("@TenPhieuNhap", TenPhieuNhap);
						command.Parameters.AddWithValue("@NgayNhap", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
						command.Parameters.AddWithValue("@MaNV", MaNV);

						command.ExecuteNonQuery();
					}

					// Đặt trạng thái đã tạo phiếu nhập
					isPhieuNhapCreated = true;

					// Hiển thị thông báo
					//MessageBox.Show("Tạo phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Vô hiệu hóa các điều khiển liên quan đến phiếu nhập
					txtTenPhieu.Enabled = false;
					cmbNhanVien.Enabled = false;
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi khi tạo phiếu nhập: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			// Thêm chi tiết hóa đơn nhập
			ThemHoaDonNhap();

			// Tải lại dữ liệu lên lưới (nếu cần)
			loaddulieulenluoi();
		}

		private void ThemHoaDonNhap()
		{
			// Kiểm tra kết nối cơ sở dữ liệu
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Chỉ tạo mã phiếu một lần
			if (string.IsNullOrEmpty(MaPhieuNhapToEdit))
			{
				txtMaPhieu.Text = MaPhieuNhapToEdit; // Hiển thị mã phiếu trên giao diện				
			}

			// Lấy thông tin từ giao diện
			string MaNCC = cmbNCC.SelectedValue?.ToString().Trim();
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();
			string SoLuong = txtSoLuong.Text.Trim();
			string DonGia = txtGia.Text.Trim();

			// Kiểm tra dữ liệu đầu vào
			errorProvider1.Clear();
			if (string.IsNullOrWhiteSpace(MaNCC) || string.IsNullOrWhiteSpace(MaNL))
			{
				MessageBox.Show("Vui lòng chọn nhà cung cấp và nguyên liệu hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (!int.TryParse(SoLuong, out int soLuongValue) || soLuongValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng không hợp lệ!");
				return;
			}
			if (!decimal.TryParse(DonGia, out decimal donGiaValue) || donGiaValue <= 0)
			{
				errorProvider1.SetError(txtGia, "Đơn giá không hợp lệ!");
				return;
			}

			try
			{
				// Tính thành tiền
				decimal thanhTienValue = soLuongValue * donGiaValue;

				// Kiểm tra dữ liệu trùng trong CSDL
				string checkQuery = @"SELECT COUNT(*) 
                              FROM CHITIETHOADONNHAP 
                              WHERE MAPHIEUNHAP = @MAPHIEUNHAP AND MANGUYENLIEU = @MANGUYENLIEU AND MANCC = @MANCC";
				SqlCommand checkCmd = new SqlCommand(checkQuery, con);
				checkCmd.Parameters.AddWithValue("@MAPHIEUNHAP", MaPhieuNhapToEdit);
				checkCmd.Parameters.AddWithValue("@MANGUYENLIEU", MaNL);
				checkCmd.Parameters.AddWithValue("@MANCC", MaNCC);

				int exists = (int)checkCmd.ExecuteScalar();

				if (exists > 0)
				{
					// Nếu dữ liệu đã tồn tại, cập nhật số lượng và thành tiền
					string updateQuery = @"UPDATE CHITIETHOADONNHAP
                                   SET SOLUONG = SOLUONG + @SOLUONG, 
                                       THANHTIEN = (SOLUONG + @SOLUONG) * DONGIA
                                   WHERE MAPHIEUNHAP = @MAPHIEUNHAP AND MANGUYENLIEU = @MANGUYENLIEU AND MANCC = @MANCC";
					SqlCommand updateCmd = new SqlCommand(updateQuery, con);
					updateCmd.Parameters.AddWithValue("@MAPHIEUNHAP", MaPhieuNhapToEdit);
					updateCmd.Parameters.AddWithValue("@MANGUYENLIEU", MaNL);
					updateCmd.Parameters.AddWithValue("@MANCC", MaNCC);
					updateCmd.Parameters.AddWithValue("@SOLUONG", soLuongValue);

					int rowsUpdated = updateCmd.ExecuteNonQuery();
					if (rowsUpdated > 0)
					{
						CapNhatSoLuongNguyenLieu(MaNL, soLuongValue); // Cập nhật tồn kho
						MessageBox.Show("Cập nhật số lượng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
				else
				{
					// Nếu dữ liệu chưa tồn tại, thêm mới
					string insertQuery = @"INSERT INTO CHITIETHOADONNHAP (MAPHIEUNHAP, MANGUYENLIEU, MANCC, SOLUONG, DONGIA, THANHTIEN)
                                   VALUES (@MAPHIEUNHAP, @MANGUYENLIEU, @MANCC, @SOLUONG, @DONGIA, @THANHTIEN)";
					SqlCommand insertCmd = new SqlCommand(insertQuery, con);
					insertCmd.Parameters.AddWithValue("@MAPHIEUNHAP", MaPhieuNhapToEdit);
					insertCmd.Parameters.AddWithValue("@MANGUYENLIEU", MaNL);
					insertCmd.Parameters.AddWithValue("@MANCC", MaNCC);
					insertCmd.Parameters.AddWithValue("@SOLUONG", soLuongValue);
					insertCmd.Parameters.AddWithValue("@DONGIA", donGiaValue);
					insertCmd.Parameters.AddWithValue("@THANHTIEN", thanhTienValue);

					int rowsInserted = insertCmd.ExecuteNonQuery();
					if (rowsInserted > 0)
					{
						CapNhatSoLuongNguyenLieu(MaNL, soLuongValue); 
						// Cập nhật tồn kho
					  MessageBox.Show("Thêm chi tiết hóa đơn nhập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		//cập nhật khi tạo phiếu nhập kho
		private void CapNhatSoLuongNguyenLieu(string maNguyenLieu, int soLuongNhap)
		{
			try
			{
				// Câu lệnh UPDATE số lượng trong bảng NGUYENLIEU
				string sqlCapNhatSoLuong = @"UPDATE NGUYENLIEU 
					SET SOLUONG = SOLUONG + @SoLuongNhap
					WHERE MANGUYENLIEU = @MaNguyenLieu";

				using (SqlCommand cmd = new SqlCommand(sqlCapNhatSoLuong, con))
				{
					// Sử dụng parameters để tránh SQL injection
					cmd.Parameters.AddWithValue("@SoLuongNhap", soLuongNhap);
					cmd.Parameters.AddWithValue("@MaNguyenLieu", maNguyenLieu);

					// Thực thi câu lệnh
					int rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected == 0)
					{
						MessageBox.Show("Không tìm thấy nguyên liệu để cập nhật");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi cập nhật số lượng: {ex.Message}");
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string MaPhieuNhap = txtMaPhieu.Text.Trim();

			// Kiểm tra đầu vào
			errorProvider1.Clear();
			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				errorProvider1.SetError(txtMaPhieu, "Mã phiếu nhập không được trống");
				MessageBox.Show("Mã phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			// Xác nhận trước khi xóa
			DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này?",
														 "Xác nhận xóa",
														 MessageBoxButtons.YesNo,
														 MessageBoxIcon.Warning);

			if (confirmResult == DialogResult.No)
			{
				return; // Người dùng chọn không xóa
			}

			// Gọi hàm xử lý xóa
			XoaHoaDonNhap();
		}

		private void XoaHoaDonNhap()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaPhieuNhap = txtMaPhieu.Text.Trim();
			string MaNCC = cmbNCC.SelectedValue?.ToString().Trim();
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();

			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				MessageBox.Show("Mã phiếu nhập không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			try
			{
				// Kiểm tra số lượng dòng trong bảng CHITIETHOADONNHAP
				string sqlCount = "SELECT COUNT(*) FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap";
				SqlCommand countCommand = new SqlCommand(sqlCount, con);
				countCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);

				int count = (int)countCommand.ExecuteScalar();

				if (count == 0)
				{
					MessageBox.Show("Không có chi tiết hóa đơn nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// Lấy số lượng nguyên liệu trước khi xóa
				string sqlGetQuantity = @"
            SELECT SOLUONG 
            FROM CHITIETHOADONNHAP 
            WHERE MAPHIEUNHAP = @MaPhieuNhap AND MANGUYENLIEU = @MaNL AND MANCC = @MaNCC";
				SqlCommand getQuantityCommand = new SqlCommand(sqlGetQuantity, con);
				getQuantityCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
				getQuantityCommand.Parameters.AddWithValue("@MaNL", MaNL);
				getQuantityCommand.Parameters.AddWithValue("@MaNCC", MaNCC);

				int soLuongDaNhap = (int)getQuantityCommand.ExecuteScalar();

				// Xóa chi tiết hóa đơn
				string sqlXoaChiTiet = "DELETE FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap AND MANGUYENLIEU = @MaNL AND MANCC = @MaNCC";
				SqlCommand deleteCommand = new SqlCommand(sqlXoaChiTiet, con);
				deleteCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
				deleteCommand.Parameters.AddWithValue("@MaNL", MaNL);
				deleteCommand.Parameters.AddWithValue("@MaNCC", MaNCC);

				deleteCommand.ExecuteNonQuery();

				// Cập nhật lại số lượng nguyên liệu trong bảng NGUYENLIEU
				string sqlUpdateSoLuong = @"
            UPDATE NGUYENLIEU
            SET SOLUONG = SOLUONG - @SoLuongDaNhap
            WHERE MANGUYENLIEU = @MaNL";
				SqlCommand updateCommand = new SqlCommand(sqlUpdateSoLuong, con);
				updateCommand.Parameters.AddWithValue("@SoLuongDaNhap", soLuongDaNhap);
				updateCommand.Parameters.AddWithValue("@MaNL", MaNL);

				updateCommand.ExecuteNonQuery();

				MessageBox.Show("Xóa chi tiết hóa đơn nhập và cập nhật số lượng nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

				// Tải lại dữ liệu nếu cần
				loaddulieulenluoi();

				// Xóa thông tin trên giao diện
				txtMaPhieu.Clear();
				txtTenPhieu.Clear();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Xóa chi tiết hóa đơn nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

	
		private void btnLammoi_Click(object sender, EventArgs e)
		{
			loaddulieulenluoi();
		}

		/*	private void btnTimkiem_Click(object sender, EventArgs e)
			{
				try
				{
					string ten = txtTimten.Text.Trim();

					String sql = "SELECT *FROM phieunhap" +
								" WHERE TENPHIEUNHAP like N'%" + ten + "%'";

					SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
					DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
					da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
					dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview
				}
				catch
				{
					MessageBox.Show("Không tìm thấy");
				}

			}*/

		private void btnThoat_Click(object sender, EventArgs e)
		{
			try
			{
				// Kiểm tra nếu chưa in hóa đơn
				if (!isPrinted)
				{
					// Hiển thị hộp thoại xác nhận
					DialogResult confirmResult = MessageBox.Show(
						"Bạn chưa in hóa đơn. Bạn có chắc chắn muốn thoát không?",
						"Xác nhận thoát",
						MessageBoxButtons.YesNo,
						MessageBoxIcon.Warning
					);

					// Nếu chọn No, không thoát
					if (confirmResult == DialogResult.No)
					{
						return;
					}
				}

				// Thoát form
				this.Close();
			}
			catch (Exception ex)
			{
				// Thông báo lỗi chi tiết (nếu cần)
				MessageBox.Show($"Lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void frmPhieuNhap_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				// Kiểm tra nếu chưa in hóa đơn
				if (!isPrinted)
				{
					// Hiển thị hộp thoại xác nhận
					DialogResult confirmResult = MessageBox.Show(
						"Bạn chưa in hóa đơn. Bạn có chắc chắn muốn thoát không?",
						"Xác nhận thoát",
						MessageBoxButtons.YesNo,
						MessageBoxIcon.Warning
					);

					// Nếu chọn No, hủy sự kiện đóng form
					if (confirmResult == DialogResult.No)
					{
						e.Cancel = true;
						return;
					}
				}
			}
			catch (Exception ex)
			{
				
				MessageBox.Show($"Lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnIn_Click(object sender, EventArgs e)
		{
			isPrinted = true; 
			InPhieuNhap frm = new InPhieuNhap(MaPhieuNhapToEdit);
			frm.ShowDialog();

			
			MaPhieuNhapToEdit = TangMa();
			txtMaPhieu.Text = MaPhieuNhapToEdit;

			
			txtTenPhieu.Clear();
			txtSoLuong.Clear();
			txtGia.Clear();
			lbThanhTien.Text = "";
			isPhieuNhapCreated = false; 

			
			txtTenPhieu.Enabled = true;
			cmbNhanVien.Enabled = true;
		}
		private void btnXem_Click(object sender, EventArgs e)
		{
			frmNguyenlieu frm = new frmNguyenlieu();
			frm.ShowDialog();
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

		#region hàm pluss

		//cập nhật khi tạo phiêu xuất kho

		/*private void CapNhatSoLuongNguyenLieuKhiXoa()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaPhieuNhap = txtMaPhieu.Text.Trim();
			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				MessageBox.Show("Mã phiếu nhập không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			try
			{
				// Truy vấn để lấy các chi tiết hóa đơn nhập cần xóa
				string sqlLayChiTiet = @"
            SELECT MANGUYENLIEU, SOLUONG 
            FROM CHITIETHOADONNHAP 
            WHERE MAPHIEUNHAP = @MaPhieuNhap";

				DataTable dtChiTiet = new DataTable();
				using (SqlDataAdapter adapter = new SqlDataAdapter(sqlLayChiTiet, con))
				{
					adapter.SelectCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
					adapter.Fill(dtChiTiet);
				}

				// Bắt đầu transaction
				using (SqlTransaction transaction = con.BeginTransaction())
				{
					try
					{
						// Cập nhật số lượng nguyên liệu
						foreach (DataRow row in dtChiTiet.Rows)
						{
							string maNguyenLieu = row["MANGUYENLIEU"].ToString();
							int soLuongXoa = Convert.ToInt32(row["SOLUONG"]);

							string sqlCapNhatSoLuong = @"
                        UPDATE NGUYENLIEU 
                        SET SOLUONG = SOLUONG - @SoLuongXoa
                        WHERE MANGUYENLIEU = @MaNguyenLieu";

							using (SqlCommand cmdCapNhat = new SqlCommand(sqlCapNhatSoLuong, con, transaction))
							{
								cmdCapNhat.Parameters.AddWithValue("@SoLuongXoa", soLuongXoa);
								cmdCapNhat.Parameters.AddWithValue("@MaNguyenLieu", maNguyenLieu);
								cmdCapNhat.ExecuteNonQuery();
							}
						}

						// Xóa chi tiết hóa đơn nhập
						string sqlXoaChiTiet = "DELETE FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap";
						using (SqlCommand cmdXoaChiTiet = new SqlCommand(sqlXoaChiTiet, con, transaction))
						{
							cmdXoaChiTiet.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
							cmdXoaChiTiet.ExecuteNonQuery();
						}

						// Xóa phiếu nhập
						string sqlXoaPhieuNhap = "DELETE FROM PHIEUNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap";
						using (SqlCommand cmdXoaPhieuNhap = new SqlCommand(sqlXoaPhieuNhap, con, transaction))
						{
							cmdXoaPhieuNhap.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
							cmdXoaPhieuNhap.ExecuteNonQuery();
						}

						// Commit transaction
						transaction.Commit();//Xác nhận và lưu vĩnh viễn các thay đổi trong một giao dịch (transaction)

						MessageBox.Show("Xóa hóa đơn nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						loaddulieulenluoi();
						
					}
					catch (Exception ex)
					{
						// Rollback transaction nếu có lỗi
						transaction.Rollback();
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Xóa hóa đơn nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
*/

		private void CapNhatSoLuongNguyenLieuKhiXuat(string maNguyenLieu, int soLuongNhap)
		{
			try
			{
				// Câu lệnh UPDATE số lượng trong bảng NGUYENLIEU
				string sqlCapNhatSoLuong = @"UPDATE NGUYENLIEU 
					SET SOLUONG = SOLUONG - @SoLuongNhap
					WHERE MANGUYENLIEU = @MaNguyenLieu";

				using (SqlCommand cmd = new SqlCommand(sqlCapNhatSoLuong, con))
				{
					// Sử dụng parameters để tránh SQL injection
					cmd.Parameters.AddWithValue("@SoLuongNhap", soLuongNhap);
					cmd.Parameters.AddWithValue("@MaNguyenLieu", maNguyenLieu);

					// Thực thi câu lệnh
					int rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected == 0)
					{
						MessageBox.Show("Không tìm thấy nguyên liệu để cập nhật");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi cập nhật số lượng: {ex.Message}");
			}
		}

		private void ThemHoaDonNhapDemo()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaHDN = MaPhieuNhapToEdit;
			string MaNCC = cmbNCC.SelectedValue.ToString().Trim(); // Lấy giá trị của combobox
			string MaNL = cmbNL.SelectedValue.ToString().Trim();
			string Soluong = txtSoLuong.Text.Trim();
			string DonGia = txtGia.Text.Trim();
			//string ThanhTien = txtThanhTien.Text.Trim();

			// Kiểm tra số lượng và đơn giá hợp lệ
			errorProvider1.Clear();


			if (string.IsNullOrWhiteSpace(DonGia) || !float.TryParse(DonGia, out float donGiaValue) || donGiaValue <= 0)
			{
				errorProvider1.SetError(txtGia, "Đơn giá không hợp lệ!");
				MessageBox.Show("Đơn giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGia.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(Soluong) || !int.TryParse(Soluong, out int soLuongValue) || soLuongValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng không hợp lệ!");
				MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtSoLuong.Focus();
				return;
			}

			// Tính thành tiền
			float thanhTienValue = soLuongValue * donGiaValue;
			//float thanhTienValue = Soluong * DonGia;

			try
			{
				// Ghép chuỗi để tạo câu lệnh SQL
				string sqlThem = "INSERT INTO CHITIETHOADONNHAP (MAPHIEUNHAP, MANGUYENLIEU, MANCC,SOLUONG,DONGIA,THANHTIEN) " +
				"VALUES ('" + MaHDN + "','" + MaNL + "','" + MaNCC + "','" + Soluong + "','" + DonGia + "','" + thanhTienValue + "')";

				SqlCommand command = new SqlCommand(sqlThem, con);
				command.ExecuteNonQuery();

				CapNhatSoLuongNguyenLieu(MaNL, soLuongValue);

			}
			catch (Exception ex)
			{
				MessageBox.Show("Thêm hóa đơn nhập thất bại. Lỗi: " + ex.Message);

			}
		}

		/*private void ThemHoaDonNhap2()
		{
			// Kiểm tra số lượng và đơn giá hợp lệ
			errorProvider1.Clear();


			if (string.IsNullOrWhiteSpace(DonGia) || !float.TryParse(DonGia, out float donGiaValue) || donGiaValue <= 0)
			{
				errorProvider1.SetError(txtGia, "Đơn giá không hợp lệ!");
				MessageBox.Show("Đơn giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGia.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(Soluong) || !int.TryParse(Soluong, out int soLuongValue) || soLuongValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng không hợp lệ!");
				MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtSoLuong.Focus();
				return;
			}

			// Tính thành tiền
			float thanhTienValue = soLuongValue * donGiaValue;
			//float thanhTienValue = Soluong * DonGia;

			// Kiểm tra dữ liệu trùng (Sản phẩm, Nhà cung cấp, Đơn giá)
			using (SqlConnection con = new SqlConnection(connectstring))
			{
				string checkQuery = @"SELECT COUNT(*) 
                              FROM CHITIETPHIEUNHAP 
                              WHERE MAPN = @MAPN 
                              AND MASP = @MASP 
                              AND MANCC = @MANCC";

				SqlCommand checkCmd = new SqlCommand(checkQuery, con);
				checkCmd.Parameters.AddWithValue("@MAPN", MAPN);
				checkCmd.Parameters.AddWithValue("@MASP", MASP);
				checkCmd.Parameters.AddWithValue("@MANCC", MANCC);


				con.Open();
				int exists = (int)checkCmd.ExecuteScalar();
				con.Close();

				if (exists > 0)
				{


					// Nếu đã tồn tại, cập nhật số lượng và thành tiền
					string updateQuery = @"UPDATE CHITIETPHIEUNHAP
                                   SET SOLUONG = SOLUONG + @SOLUONG, 
                                       THANHTIEN = (SOLUONG + @SOLUONG) * @DONGIA  -- Tính lại thành tiền
                                   WHERE MAPN = @MAPN AND MASP = @MASP AND MANCC = @MANCC AND DONGIA = @DONGIA";
					SqlCommand updateCmd = new SqlCommand(updateQuery, con);
					updateCmd.Parameters.AddWithValue("@MAPN", MAPN);
					updateCmd.Parameters.AddWithValue("@MASP", MASP);
					updateCmd.Parameters.AddWithValue("@MANCC", MANCC);
					updateCmd.Parameters.AddWithValue("@SOLUONG", decimal.Parse(txt_soluong.Text));
					updateCmd.Parameters.AddWithValue("@DONGIA", dongia); // Thêm tham số Đơn giá

					con.Open();
					int result = updateCmd.ExecuteNonQuery();
					con.Close();

					if (result > 0)
					{
						Loadchitietphieunhap(); // Tải lại danh sách chi tiết phiếu nhập
						MessageBox.Show("Cập nhật số lượng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					else
					{
						MessageBox.Show("Không thể thay đổi đơn giá!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				else
				{
					// Chèn dữ liệu mới nếu chưa tồn tại
					string insertQuery = @"INSERT INTO CHITIETPHIEUNHAP (MAPN, MASP, MANCC, SOLUONG, DONGIA, THANHTIEN)
                                   VALUES (@MAPN, @MASP, @MANCC, @SOLUONG, @DONGIA, @THANHTIEN)";
					SqlCommand insertCmd = new SqlCommand(insertQuery, con);

					insertCmd.Parameters.AddWithValue("@MAPN", MAPN);
					insertCmd.Parameters.AddWithValue("@MASP", MASP);
					insertCmd.Parameters.AddWithValue("@MANCC", MANCC);
					insertCmd.Parameters.AddWithValue("@SOLUONG", decimal.Parse(txt_soluong.Text));
					insertCmd.Parameters.AddWithValue("@DONGIA", dongia);
					insertCmd.Parameters.AddWithValue("@THANHTIEN", decimal.Parse(txt_thanhtien.Text, NumberStyles.Currency, CultureInfo.GetCultureInfo("vi-VN")));

					con.Open();
					int result = insertCmd.ExecuteNonQuery();
					con.Close();

					if (result > 0)
					{
						//Loadchitietphieunhap(); // Tải lại danh sách chi tiết phiếu nhập
						MessageBox.Show("Thêm chi tiết phiếu nhập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					else
					{
						MessageBox.Show("Thêm chi tiết phiếu nhập thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}*/


		private void btnSua_Click(object sender, EventArgs e)
		{
			string MaPhieuNhap = txtMaPhieu.Text.Trim();
			string TenPhieuNhap = txtTenPhieu.Text.Trim();
			//string NgayNhap = dtpNgay.Text;

			// Kiểm tra đầu vào
			errorProvider1.Clear();
			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				errorProvider1.SetError(txtMaPhieu, "Mã phiếu nhập không được trống");
				MessageBox.Show("Mã phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			if (string.IsNullOrEmpty(TenPhieuNhap))
			{
				errorProvider1.SetError(txtTenPhieu, "Tên phiếu nhập không được trống");
				MessageBox.Show("Tên phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenPhieu.Focus();
				return;
			}

			// Câu lệnh SQL để cập nhật thông tin phiếu nhập
			string sqlsua = "UPDATE PHIEUNHAP " +
							"SET TENPHIEUNHAP = N'" + TenPhieuNhap + "' " +
							"WHERE MAPHIEUNHAP = '" + MaPhieuNhap + "'";

			try
			{
				// Tạo đối tượng SqlCommand
				SqlCommand command = new SqlCommand(sqlsua, con);

				// Thực thi câu lệnh SQL
				int rowsAffected = command.ExecuteNonQuery();

				if (rowsAffected > 0)
				{
					MessageBox.Show("Sửa phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Tải lại dữ liệu lên giao diện (nếu có)
					loaddulieulenluoi();
				}
				else
				{
					MessageBox.Show("Không tìm thấy phiếu nhập cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Sửa phiếu nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		private void SuaHoaDonNhap(string MaPhieu)
		{
			// Kiểm tra kết nối cơ sở dữ liệu
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Lấy dữ liệu từ giao diện (ComboBox, TextBox, ...)
			string MaNCC = cmbNCC.SelectedValue.ToString().Trim(); // Lấy giá trị của ComboBox nhà cung cấp
			string MaNL = cmbNL.SelectedValue.ToString().Trim();  // Lấy giá trị của ComboBox nguyên liệu

			try
			{
				// Câu lệnh SQL để cập nhật dữ liệu
				string sqlSua = "UPDATE CHITIETHOADONNHAP " +
								"SET MANGUYENLIEU = @MaNL, MANCC = @MaNCC " +
								"WHERE MAPHIEUNHAP = @MaPhieu";

				// Khởi tạo SqlCommand
				SqlCommand command = new SqlCommand(sqlSua, con);

				// Thêm tham số để tránh SQL Injection
				command.Parameters.AddWithValue("@MaNL", MaNL);
				command.Parameters.AddWithValue("@MaNCC", MaNCC);
				command.Parameters.AddWithValue("@MaPhieu", MaPhieu);

				// Thực thi câu lệnh
				int rowsAffected = command.ExecuteNonQuery();

				if (rowsAffected > 0)
				{
					MessageBox.Show("Cập nhật hóa đơn nhập thành công!");
					// Gọi lại hàm để load dữ liệu lên lưới nếu cần
					// loaddulieulenluoi();
				}
				else
				{
					MessageBox.Show("Không tìm thấy hóa đơn nhập để cập nhật.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Cập nhật hóa đơn nhập thất bại. Lỗi: " + ex.Message);
			}
		}


		private void btnXoa_Click2(object sender, EventArgs e)
		{
			string MaPhieuNhap = txtMaPhieu.Text.Trim();
			string MaNCC = cmbNCC.SelectedValue?.ToString().Trim();
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();

			// Kiểm tra đầu vào
			errorProvider1.Clear();
			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				errorProvider1.SetError(txtMaPhieu, "Mã phiếu nhập không được trống");
				MessageBox.Show("Mã phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			// Xác nhận trước khi xóa
			DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này?",
														 "Xác nhận xóa",
														 MessageBoxButtons.YesNo,
														 MessageBoxIcon.Warning);

			if (confirmResult == DialogResult.No)
			{
				return; // Người dùng chọn không xóa
			}

			// Câu lệnh SQL để xóa phiếu nhập
			//string sqlxoa = "DELETE FROM PHIEUNHAP WHERE MAPHIEUNHAP = '" + MaPhieuNhap + "'";
			string sqlxoa = "DELETE FROM PHIEUNHAP WHERE MAPHIEUNHAP = '" + MaPhieuNhap + "' " +
				"and MANGUYENLIEU = '" + MaNL + "' " +
				" and MANCC = '" + MaNCC + "' ";

			try
			{
				// Tạo đối tượng SqlCommand
				SqlCommand command = new SqlCommand(sqlxoa, con);

				// Thực thi câu lệnh SQL
				int rowsAffected = command.ExecuteNonQuery();

				if (rowsAffected > 0)
				{
					MessageBox.Show("Xóa phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					XoaHoaDonNhap();

					loaddulieulenluoi();

					// Xóa thông tin trên các ô nhập liệu
					txtMaPhieu.Clear();
					txtTenPhieu.Clear();

				}
				else
				{
					MessageBox.Show("Không tìm thấy phiếu nhập cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Xóa phiếu nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void XoaHoaDonNhap2()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaPhieuNhap = txtMaPhieu.Text.Trim();
			string MaNCC = cmbNCC.SelectedValue?.ToString().Trim();
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();

			// Kiểm tra đầu vào
			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				MessageBox.Show("Mã phiếu nhập không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			try
			{
				// Câu lệnh SQL để xóa các bản ghi trong bảng CHITIETHOADONNHAP
				string sqlXoaChiTiet = "DELETE FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap and MANGUYENLIEU=@MaNL and MANCC=@MaNCC";

				SqlCommand command = new SqlCommand(sqlXoaChiTiet, con);
				command.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
				command.Parameters.AddWithValue("@MaNL", MaNL);
				command.Parameters.AddWithValue("@MaNCC", MaNCC);

				// Thực thi câu lệnh SQL
				int rowsAffected = command.ExecuteNonQuery();

				if (rowsAffected > 0)
				{
					MessageBox.Show("Xóa chi tiết hóa đơn nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Cập nhật giao diện hoặc tải lại dữ liệu nếu cần
					loaddulieulenluoi();

					// Xóa thông tin trên các ô nhập liệu
					txtMaPhieu.Clear();
					txtTenPhieu.Clear();
				}
				else
				{
					//MessageBox.Show("Không tìm thấy chi tiết hóa đơn nhập cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Xóa chi tiết hóa đơn nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void XoaHoaDonNhapDemo()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaPhieuNhap = txtMaPhieu.Text.Trim();
			string MaNCC = cmbNCC.SelectedValue?.ToString().Trim();
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();

			// Kiểm tra đầu vào
			if (string.IsNullOrEmpty(MaPhieuNhap))
			{
				MessageBox.Show("Mã phiếu nhập không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			try
			{
				// Kiểm tra số lượng dòng trong bảng CHITIETHOADONNHAP
				string sqlCount = "SELECT COUNT(*) FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap";
				SqlCommand countCommand = new SqlCommand(sqlCount, con);
				countCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);

				int count = (int)countCommand.ExecuteScalar();

				if (count == 0)
				{
					MessageBox.Show("Không có chi tiết hóa đơn nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (count > 1)
				{
					// Xóa các dòng trong bảng CHITIETHOADONNHAP
					string sqlXoaChiTiet = "DELETE FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap and MANGUYENLIEU=@MaNL and MANCC=@MaNCC";
					SqlCommand deleteCommand = new SqlCommand(sqlXoaChiTiet, con);
					deleteCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
					deleteCommand.Parameters.AddWithValue("@MaNL", MaNL);
					deleteCommand.Parameters.AddWithValue("@MaNCC", MaNCC);

					deleteCommand.ExecuteNonQuery();

					MessageBox.Show("Đã xóa các chi tiết hóa đơn nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else if (count == 1)
				{
					// Xóa dòng cuối cùng trong CHITIETHOADONNHAP
					string sqlXoaChiTiet = "DELETE FROM CHITIETHOADONNHAP WHERE MAPHIEUNHAP = @MaPhieuNhap and MANGUYENLIEU=@MaNL and MANCC=@MaNCC";
					SqlCommand deleteChiTietCommand = new SqlCommand(sqlXoaChiTiet, con);
					deleteChiTietCommand.Parameters.AddWithValue("@MaPhieuNhap", MaPhieuNhap);
					deleteChiTietCommand.Parameters.AddWithValue("@MaNL", MaNL);
					deleteChiTietCommand.Parameters.AddWithValue("@MaNCC", MaNCC);

					deleteChiTietCommand.ExecuteNonQuery();



					MessageBox.Show("Đã xóa chi tiết thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}

				// Tải lại dữ liệu nếu cần
				loaddulieulenluoi();

				// Xóa thông tin trên giao diện
				txtMaPhieu.Clear();
				txtTenPhieu.Clear();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Xóa chi tiết hóa đơn nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnThem_Click2(object sender, EventArgs e)
		{
			string MaPhieuNhap = TangMa(); // Hàm tạo mã phiếu nhập tự động
			string TenPhieuNhap = txtTenPhieu.Text.Trim();
			string MaNV = cmbNhanVien.SelectedValue.ToString().Trim();

			// Chỉ tạo mã phiếu một lần
			if (string.IsNullOrEmpty(MaPhieuNhapToEdit))
			{
				txtMaPhieu.Text = MaPhieuNhapToEdit; // Hiển thị mã phiếu trên giao diện				
			}

			// Xóa các lỗi trước đó (nếu có)
			errorProvider1.Clear();

			// Kiểm tra đầu vào
			if (string.IsNullOrEmpty(MaPhieuNhapToEdit))
			{
				errorProvider1.SetError(txtMaPhieu, "Mã phiếu nhập không được trống");
				MessageBox.Show("Mã phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			if (string.IsNullOrEmpty(TenPhieuNhap))
			{
				errorProvider1.SetError(txtTenPhieu, "Tên phiếu nhập không được trống");
				MessageBox.Show("Tên phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenPhieu.Focus();
				return;
			}

			if (string.IsNullOrEmpty(MaNV))
			{
				errorProvider1.SetError(txtMaPhieu, "Nhân viên không được trống");
				MessageBox.Show("Nhân viên nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			string Soluong = txtSoLuong.Text.Trim();
			string DonGia = txtGia.Text.Trim();
			//string ThanhTien = txtThanhTien.Text.Trim();

			// Kiểm tra số lượng và đơn giá hợp lệ
			errorProvider1.Clear();


			if (string.IsNullOrWhiteSpace(DonGia) || !float.TryParse(DonGia, out float donGiaValue) || donGiaValue <= 0)
			{
				errorProvider1.SetError(txtGia, "Đơn giá không hợp lệ!");
				MessageBox.Show("Đơn giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGia.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(Soluong) || !int.TryParse(Soluong, out int soLuongValue) || soLuongValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng không hợp lệ!");
				MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtSoLuong.Focus();
				return;
			}

			// Câu lệnh SQL để thêm mới phiếu nhập
			string sqlthem = "INSERT INTO PHIEUNHAP (MAPHIEUNHAP, TENPHIEUNHAP, NGAYNHAP,MANV) " +
							 "VALUES ('" + MaPhieuNhap + "', N'" + TenPhieuNhap + "', '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + MaNV + "')";

			try
			{

				// Tạo đối tượng SqlCommand
				SqlCommand command = new SqlCommand(sqlthem, con);

				// Thực thi câu lệnh SQL
				command.ExecuteNonQuery();

				// Gọi hàm thêm hóa đơn nhập
				ThemHoaDonNhap();

				MessageBox.Show("Thêm hóa đơn nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

				txtTenPhieu.Enabled = false; // Vô hiệu hóa chỉnh sửa mã phiếu nhập
				cmbNhanVien.Enabled = false; // Vô hiệu hóa chỉnh sửa nhà cung cấp
											 // 	
				loaddulieulenluoi();

			}
			catch (Exception ex)
			{
				MessageBox.Show($"Thêm phiếu nhập thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion

	
	}
}
