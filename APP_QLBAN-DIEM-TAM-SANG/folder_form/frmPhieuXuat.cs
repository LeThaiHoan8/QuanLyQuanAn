using APP_QLBAN_DIEM_TAM_SANG.folder_in_an_report_;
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
using System.Text.RegularExpressions;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmPhieuXuat : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();
		private string MaPhieuXuatToEdit = null;
		private bool isPhieuXuatCreated = false;
		private bool isPrinted = false;
		public frmPhieuXuat()
		{
			InitializeComponent();
		}
		private void frmPhieuXuat_Load(object sender, EventArgs e)
		{
			MaPhieuXuatToEdit = TangMa();
			txtMaPhieu.Enabled = false;
			txtMaPhieu.Text = MaPhieuXuatToEdit;
			ketnoicsdl();
			loaddulieulenluoi();
			dinhdangluoi();

			
			loadcombobox2(cmbNL);
			loadcombobox3(cmbNhanVien);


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
		private void loaddulieulenluoi()
		{
			/*string sql = "select ct.MAPHIEUXUAT, p.Tenphieuxuat,  p.NGAYXUAT, nl.TENNGUYENLIEU, ct.SOLUONGXUAT, nv.TENNV " +
				" from CHITIETPHIEUXUAT ct,NGUYENLIEU nl,PHIEUXUAT p, NhanVien nv" +
				"  where  ct.MANGUYENLIEU=nl.MANGUYENLIEU and ct.MAPHIEUXUAT = p.MAPHIEUXUAT and nv.Manv=p.MANV";*/

			string sql = "select ct.MAPHIEUXUAT, p.Tenphieuxuat,  p.NGAYXUAT, nl.TENNGUYENLIEU, ct.SOLUONGXUAT, nv.TENNV " +
				" from CHITIETPHIEUXUAT ct,NGUYENLIEU nl,PHIEUXUAT p, NhanVien nv" +
				"  where  ct.MANGUYENLIEU=nl.MANGUYENLIEU and ct.MAPHIEUXUAT = p.MAPHIEUXUAT and nv.Manv=p.MANV and ct.MAPHIEUXUAT= '"+MaPhieuXuatToEdit+"'";
			SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
			DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
			da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
			dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview

		}
		private void dataGridView1_CellMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
		{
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
				
				txtTenPhieu.Text = "";


				return;
			}

			//Nếu e.RowIndex nằm trong phạm vi hợp lệ, tiếp tục các bước kiểm tra và lấy dữ liệu.
			if (e.RowIndex >= 0) //lệnh này tránh người dùng click sai làm chạy vào code
			{

				txtMaPhieu.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
				txtTenPhieu.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
				cmbNL.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
				txtSoLuong.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
			//	txtGia.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
				//lbThanhTien.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString() + "\t " + "VNĐ";
				cmbNhanVien.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
			}
		}


		private string TangMa()
		{

			string sql = "SELECT TOP 1 MAPHIEUXUAT FROM PHIEUXUAT " +
						 "WHERE MAPHIEUXUAT LIKE 'PX%' " +
						 "ORDER BY MAPHIEUXUAT DESC";


			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMaLop = result.ToString();


					if (maxMaLop.StartsWith("PX") && int.TryParse(maxMaLop.Substring(2), out int maxNumber))
					{

						maxNumber += 1;
						return "PX" + maxNumber.ToString("D3");
					}
					else
					{

						return "PX001";
					}
				}
				else
				{

					return "PX001";
				}
			}
		}


		//hàm định dạng lưới 
		private void dinhdangluoi()
		{
			dataGridView1.Columns[0].HeaderText = "Mã phiếu xuất";
			dataGridView1.Columns[0].Width = 110;
			dataGridView1.Columns[1].HeaderText = "Tên phiếu xuất";
			dataGridView1.Columns[1].Width = 130;
			dataGridView1.Columns[2].HeaderText = "Ngày lập";
			dataGridView1.Columns[2].Width = 130;
			
			dataGridView1.Columns[3].HeaderText = "Nguyên liệu";
			dataGridView1.Columns[3].Width = 130;
			dataGridView1.Columns[4].HeaderText = "Số Lượng";
			dataGridView1.Columns[4].Width = 130;
			/*dataGridView1.Columns[5].HeaderText = "Đơn Giá xuất";
			dataGridView1.Columns[5].Width = 130;
			dataGridView1.Columns[6].HeaderText = "Thành Tiền";
			dataGridView1.Columns[6].Width = 130;*/
			dataGridView1.Columns[5].HeaderText = "Nhân Viên Lập";
			dataGridView1.Columns[5].Width = 130;



		}

		//---------------------------------------LOAD COMBOBOX---------------------------------------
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
		private void btnThem_Click(object sender, EventArgs e)
		{
			string MaPhieuXuat = MaPhieuXuatToEdit ?? TangMa();
			MaPhieuXuatToEdit = MaPhieuXuat;
			string TenPhieuXuat = txtTenPhieu.Text.Trim();
			string MaNV = cmbNhanVien.SelectedValue?.ToString().Trim();

			// Xóa các lỗi cũ
			errorProvider1.Clear();

			// Kiểm tra dữ liệu đầu vào
			if (string.IsNullOrEmpty(TenPhieuXuat))
			{
				errorProvider1.SetError(txtTenPhieu, "Tên phiếu xuất không được trống");
				txtTenPhieu.Focus();
				return;
			}

			if (string.IsNullOrEmpty(MaNV))
			{
				errorProvider1.SetError(cmbNhanVien, "Nhân viên không được trống");
				cmbNhanVien.Focus();
				return;
			}

			// Kiểm tra số lượng nguyên liệu trước khi tạo chi tiết phiếu xuất
			if (!KiemTraSoLuongNguyenLieu())
			{
				MessageBox.Show("Số lượng nguyên liệu không đủ để xuất kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Thêm mới phiếu xuất (nếu chưa tồn tại)
			if (!isPhieuXuatCreated)
			{
				string sqlInsertPhieuXuat = @"INSERT INTO PHIEUXUAT (MAPHIEUXUAT, TENPHIEUXUAT, NGAYXUAT, MANV)
                                      VALUES (@MAPHIEUXUAT, @TENPHIEUXUAT, @NGAYXUAT, @MANV)";
				try
				{
					using (SqlCommand cmd = new SqlCommand(sqlInsertPhieuXuat, con))
					{
						cmd.Parameters.AddWithValue("@MAPHIEUXUAT", MaPhieuXuat);
						cmd.Parameters.AddWithValue("@TENPHIEUXUAT", TenPhieuXuat);
						cmd.Parameters.AddWithValue("@NGAYXUAT", DateTime.Now);
						cmd.Parameters.AddWithValue("@MANV", MaNV);

						cmd.ExecuteNonQuery();
						isPhieuXuatCreated = true;

						// Vô hiệu hóa các điều khiển liên quan đến phiếu xuất
						txtTenPhieu.Enabled = false;
						cmbNhanVien.Enabled = false;

						MessageBox.Show("Thêm phiếu xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi thêm phiếu xuất: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			// Thêm chi tiết phiếu xuất
			ThemHoaDonXuat();

			// Tải lại dữ liệu
			loaddulieulenluoi();
			txtMaPhieu.Text = TangMa(); // Cập nhật mã phiếu mới
		}

		private bool KiemTraSoLuongNguyenLieu()
		{
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();
			string SoLuongXuat = txtSoLuong.Text.Trim();

			if (string.IsNullOrEmpty(MaNL))
			{
				errorProvider1.SetError(cmbNL, "Nguyên liệu không được trống");
				cmbNL.Focus();
				return false;
			}

			if (!int.TryParse(SoLuongXuat, out int soLuongXuatValue) || soLuongXuatValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng xuất không hợp lệ");
				txtSoLuong.Focus();
				return false;
			}

			// Kiểm tra số lượng tồn kho
			string sqlCheck = "SELECT SOLUONG FROM NGUYENLIEU WHERE MANGUYENLIEU = @MaNL";
			using (SqlCommand cmd = new SqlCommand(sqlCheck, con))
			{
				cmd.Parameters.AddWithValue("@MaNL", MaNL);

				object result = cmd.ExecuteScalar();
				if (result != null && int.TryParse(result.ToString(), out int soLuongTon))
				{
					if (soLuongTon < soLuongXuatValue)
					{
						return false; // Không đủ số lượng
					}
				}
				else
				{
					MessageBox.Show("Nguyên liệu không tồn tại trong kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return false;
				}
			}

			return true; // Đủ số lượng
		}

		private void CapNhatSoLuongNguyenLieu(string maNguyenLieu, int soLuongThayDoi)
		{
			try
			{
				string sqlCapNhatSoLuong = @"
            UPDATE NGUYENLIEU
            SET SOLUONG = SOLUONG + @SoLuongThayDoi
            WHERE MANGUYENLIEU = @MaNguyenLieu AND SOLUONG + @SoLuongThayDoi >= 0";

				using (SqlCommand cmd = new SqlCommand(sqlCapNhatSoLuong, con))
				{
					cmd.Parameters.AddWithValue("@SoLuongThayDoi", soLuongThayDoi);
					cmd.Parameters.AddWithValue("@MaNguyenLieu", maNguyenLieu);

					int rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected == 0)
					{
						MessageBox.Show("Không đủ nguyên liệu để xuất kho hoặc không tìm thấy nguyên liệu.");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi cập nhật số lượng nguyên liệu: {ex.Message}");
			}
		}

		private void ThemHoaDonXuat()
		{
			string MaPhieuXuat = MaPhieuXuatToEdit;
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();
			string SoLuongXuat = txtSoLuong.Text.Trim();

			// Kiểm tra dữ liệu đầu vào
			if (string.IsNullOrEmpty(MaNL))
			{
				errorProvider1.SetError(cmbNL, "Nguyên liệu không được trống");
				cmbNL.Focus();
				return;
			}

			if (!int.TryParse(SoLuongXuat, out int soLuongXuatValue) || soLuongXuatValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng xuất không hợp lệ");
				txtSoLuong.Focus();
				return;
			}

			try
			{
				// Kiểm tra tồn tại chi tiết phiếu xuất
				string sqlCheck = @"SELECT COUNT(*) 
                            FROM CHITIETPHIEUXUAT 
                            WHERE MAPHIEUXUAT = @MAPHIEUXUAT AND MANGUYENLIEU = @MANGUYENLIEU";
				using (SqlCommand checkCmd = new SqlCommand(sqlCheck, con))
				{
					checkCmd.Parameters.AddWithValue("@MAPHIEUXUAT", MaPhieuXuat);
					checkCmd.Parameters.AddWithValue("@MANGUYENLIEU", MaNL);

					int exists = (int)checkCmd.ExecuteScalar();

					if (exists > 0)
					{
						// Cập nhật số lượng nếu đã tồn tại
						string sqlUpdate = @"UPDATE CHITIETPHIEUXUAT
                                     SET SOLUONGXUAT = SOLUONGXUAT + @SOLUONGXUAT
                                     WHERE MAPHIEUXUAT = @MAPHIEUXUAT AND MANGUYENLIEU = @MANGUYENLIEU";
						using (SqlCommand updateCmd = new SqlCommand(sqlUpdate, con))
						{
							updateCmd.Parameters.AddWithValue("@MAPHIEUXUAT", MaPhieuXuat);
							updateCmd.Parameters.AddWithValue("@MANGUYENLIEU", MaNL);
							updateCmd.Parameters.AddWithValue("@SOLUONGXUAT", soLuongXuatValue);

							updateCmd.ExecuteNonQuery();
						}
					}
					else
					{
						// Thêm mới chi tiết phiếu xuất
						string sqlInsert = @"INSERT INTO CHITIETPHIEUXUAT (MAPHIEUXUAT, MANGUYENLIEU, SOLUONGXUAT)
                                     VALUES (@MAPHIEUXUAT, @MANGUYENLIEU, @SOLUONGXUAT)";
						using (SqlCommand insertCmd = new SqlCommand(sqlInsert, con))
						{
							insertCmd.Parameters.AddWithValue("@MAPHIEUXUAT", MaPhieuXuat);
							insertCmd.Parameters.AddWithValue("@MANGUYENLIEU", MaNL);
							insertCmd.Parameters.AddWithValue("@SOLUONGXUAT", soLuongXuatValue);

							insertCmd.ExecuteNonQuery();
						}
					}
				}

				// Cập nhật tồn kho
				CapNhatSoLuongNguyenLieu(MaNL, -soLuongXuatValue); // Trừ số lượng xuất
				MessageBox.Show("Cập nhật chi tiết phiếu xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi thêm chi tiết phiếu xuất: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		//-----------------------------------------------------------------
	

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string MaPhieu = txtMaPhieu.Text.Trim();

			// Kiểm tra đầu vào
			errorProvider1.Clear();
			if (string.IsNullOrEmpty(MaPhieu))
			{
				errorProvider1.SetError(txtMaPhieu, "Mã phiếu xuất không được trống");
				MessageBox.Show("Mã phiếu xuất không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			// Xác nhận trước khi xóa
			DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu xuất này?",
														 "Xác nhận xóa",
														 MessageBoxButtons.YesNo,
														 MessageBoxIcon.Warning);

			if (confirmResult == DialogResult.No)
			{
				return; // Người dùng chọn không xóa
			}
			XoaHoaDonXuat();
		}

		private void XoaHoaDonXuat()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaPhieuXuat = txtMaPhieu.Text.Trim();
			string MaNL = cmbNL.SelectedValue?.ToString().Trim();

			// Kiểm tra đầu vào
			if (string.IsNullOrEmpty(MaPhieuXuat))
			{
				MessageBox.Show("Mã phiếu xuất không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			try
			{
				// Kiểm tra số lượng dòng trong bảng CHITIETPHIEUXUAT
				string sqlCount = "SELECT COUNT(*) FROM CHITIETPHIEUXUAT WHERE MAPHIEUXUAT = @MaPhieuXuat";
				SqlCommand countCommand = new SqlCommand(sqlCount, con);
				countCommand.Parameters.AddWithValue("@MaPhieuXuat", MaPhieuXuat);

				int count = (int)countCommand.ExecuteScalar();

				if (count == 0)
				{
					MessageBox.Show("Không có chi tiết phiếu xuất nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// Lấy số lượng nguyên liệu trước khi xóa
				string sqlGetQuantity = @"
            SELECT SOLUONGXUAT 
            FROM CHITIETPHIEUXUAT 
            WHERE MAPHIEUXUAT = @MaPhieuXuat AND MANGUYENLIEU = @MaNL";
				SqlCommand getQuantityCommand = new SqlCommand(sqlGetQuantity, con);
				getQuantityCommand.Parameters.AddWithValue("@MaPhieuXuat", MaPhieuXuat);
				getQuantityCommand.Parameters.AddWithValue("@MaNL", MaNL);

				int soLuongXuat = (int)getQuantityCommand.ExecuteScalar();

				// Xóa chi tiết phiếu xuất
				string sqlXoaChiTiet = "DELETE FROM CHITIETPHIEUXUAT WHERE MAPHIEUXUAT = @MaPhieuXuat AND MANGUYENLIEU = @MaNL";
				SqlCommand deleteCommand = new SqlCommand(sqlXoaChiTiet, con);
				deleteCommand.Parameters.AddWithValue("@MaPhieuXuat", MaPhieuXuat);
				deleteCommand.Parameters.AddWithValue("@MaNL", MaNL);

				deleteCommand.ExecuteNonQuery();

				// Cập nhật lại số lượng nguyên liệu trong bảng NGUYENLIEU
				string sqlUpdateSoLuong = @"
            UPDATE NGUYENLIEU
            SET SOLUONG = SOLUONG + @SoLuongXuat
            WHERE MANGUYENLIEU = @MaNL";
				SqlCommand updateCommand = new SqlCommand(sqlUpdateSoLuong, con);
				updateCommand.Parameters.AddWithValue("@SoLuongXuat", soLuongXuat);
				updateCommand.Parameters.AddWithValue("@MaNL", MaNL);

				updateCommand.ExecuteNonQuery();

				MessageBox.Show("Xóa chi tiết phiếu xuất và cập nhật số lượng nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

				// Tải lại dữ liệu nếu cần
				loaddulieulenluoi();

				// Xóa thông tin trên giao diện
				txtMaPhieu.Clear();
				txtTenPhieu.Clear();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Xóa chi tiết phiếu xuất thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		private void btnLammoi_Click(object sender, EventArgs e)
		{
			loaddulieulenluoi();
		}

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
		private void frmPhieuXuat_FormClosing(object sender, FormClosingEventArgs e)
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
			InPhieuXuat frm=new InPhieuXuat(MaPhieuXuatToEdit);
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

		/*private void btnTimkiem_Click(object sender, EventArgs e)
		{
			try
			{
				string ten = txtTimten.Text.Trim();

				String sql = "SELECT *FROM PHIEUXUAT" +
							" WHERE TENPHIEUXUAT like N'%" + ten + "%'";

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

		private void btnXem_Click(object sender, EventArgs e)
		{
			frmNguyenlieu frm = new frmNguyenlieu();
			frm.ShowDialog();
		}
		//-------------------------------------------------------------
		private void ThemHoaDonXuat2()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string MaHDX = MaPhieuXuatToEdit;
			
			string MaNL = cmbNL.SelectedValue.ToString().Trim();
			string Soluong = txtSoLuong.Text.Trim();
		

			// Kiểm tra số lượng và đơn giá hợp lệ
			errorProvider1.Clear();

			if (string.IsNullOrWhiteSpace(Soluong) || !int.TryParse(Soluong, out int soLuongValue) || soLuongValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng không hợp lệ!");
				MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtSoLuong.Focus();
				return;
			}

			

			try
			{
				// Ghép chuỗi để tạo câu lệnh SQL
				string sqlThem = "INSERT INTO CHITIETPHIEUXUAT (MAPHIEUXUAT, MANGUYENLIEU,SOLUONGXUAT) " +
				"VALUES ('" + MaHDX + "','" + MaNL + "','" + Soluong + "')";

				SqlCommand command = new SqlCommand(sqlThem, con);
				command.ExecuteNonQuery();

				//CapNhatSoLuongNguyenLieu(MaNL, soLuongValue);

			}
			catch (Exception ex)
			{
				MessageBox.Show("Thêm hóa đơn nhập thất bại. Lỗi: " + ex.Message);

			}
		}

		private void btnThem_ClickDemo(object sender, EventArgs e)
		{
			string MaPhieu = TangMa(); // Hàm tạo mã phiếu nhập tự động
			MaPhieuXuatToEdit = MaPhieu;

			string TenPhieu = txtTenPhieu.Text.Trim();
			//	string NgayNhap = dtpNgay.Text;
			string MaNV = cmbNhanVien.SelectedValue.ToString().Trim();



			// Xóa các lỗi trước đó (nếu có)
			errorProvider1.Clear();

			// Kiểm tra đầu vào
			if (string.IsNullOrEmpty(MaPhieu))
			{
				errorProvider1.SetError(txtMaPhieu, "Mã phiếu nhập không được trống");
				MessageBox.Show("Mã phiếu nhập không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaPhieu.Focus();
				return;
			}

			if (string.IsNullOrEmpty(TenPhieu))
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

			//string ThanhTien = txtThanhTien.Text.Trim();

			// Kiểm tra số lượng và đơn giá hợp lệ
			errorProvider1.Clear();



			if (string.IsNullOrWhiteSpace(Soluong) || !int.TryParse(Soluong, out int soLuongValue) || soLuongValue <= 0)
			{
				errorProvider1.SetError(txtSoLuong, "Số lượng không hợp lệ!");
				MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtSoLuong.Focus();
				return;
			}

			// Câu lệnh SQL để thêm mới phiếu nhập
			string sqlthem = "INSERT INTO PHIEUXUAT (MAPHIEUXUAT, TENPHIEUXUAT, NGAYXUAT, MANV) " +
							 "VALUES ('" + MaPhieu + "', N'" + TenPhieu + "', '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + MaNV + "')";

			try
			{

				// Tạo đối tượng SqlCommand
				SqlCommand command = new SqlCommand(sqlthem, con);

				// Thực thi câu lệnh SQL
				command.ExecuteNonQuery();

				ThemHoaDonXuat();

				MessageBox.Show("Thêm hóa đơn xuất thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

				// Tải lại dữ liệu
				loaddulieulenluoi();
				txtMaPhieu.Text = TangMa();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Thêm phiếu xuất thất bại\nLỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnThem_ClickCan(object sender, EventArgs e)
		{
			// Lấy mã phiếu xuất tự động
			/*	string MaPhieuXuat = MaPhieuXuatToEdit ?? TangMa();
				MaPhieuXuatToEdit = MaPhieuXuat;*/


			string MaPhieuXuat = MaPhieuXuatToEdit;
			string TenPhieuXuat = txtTenPhieu.Text.Trim();
			string MaNV = cmbNhanVien.SelectedValue?.ToString().Trim();

			// Xóa các lỗi cũ
			errorProvider1.Clear();

			// Kiểm tra dữ liệu đầu vào
			if (string.IsNullOrEmpty(TenPhieuXuat))
			{
				errorProvider1.SetError(txtTenPhieu, "Tên phiếu xuất không được trống");
				txtTenPhieu.Focus();
				return;
			}

			if (string.IsNullOrEmpty(MaNV))
			{
				errorProvider1.SetError(cmbNhanVien, "Nhân viên không được trống");
				cmbNhanVien.Focus();
				return;
			}

			// Thêm mới phiếu xuất (nếu chưa tồn tại)
			if (!isPhieuXuatCreated)
			{
				string sqlInsertPhieuXuat = @"INSERT INTO PHIEUXUAT (MAPHIEUXUAT, TENPHIEUXUAT, NGAYXUAT, MANV)
                                      VALUES (@MAPHIEUXUAT, @TENPHIEUXUAT, @NGAYXUAT, @MANV)";
				try
				{
					using (SqlCommand cmd = new SqlCommand(sqlInsertPhieuXuat, con))
					{
						cmd.Parameters.AddWithValue("@MAPHIEUXUAT", MaPhieuXuat);
						cmd.Parameters.AddWithValue("@TENPHIEUXUAT", TenPhieuXuat);
						cmd.Parameters.AddWithValue("@NGAYXUAT", DateTime.Now);
						cmd.Parameters.AddWithValue("@MANV", MaNV);

						cmd.ExecuteNonQuery();
						isPhieuXuatCreated = true;

						// Vô hiệu hóa các điều khiển liên quan đến phiếu xuất
						txtTenPhieu.Enabled = false;
						cmbNhanVien.Enabled = false;

						MessageBox.Show("Thêm phiếu xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi thêm phiếu xuất: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			// Thêm chi tiết phiếu xuất
			ThemHoaDonXuat();

			// Tải lại dữ liệu
			loaddulieulenluoi();
			txtMaPhieu.Text = TangMa(); // Cập nhật mã phiếu mới
		}


		//cập nhật khi tạo phiếu nhập kho
		private void CapNhatSoLuongNguyenLieuCan(string maNguyenLieu, int soLuongNhap)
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

	
	}
}
