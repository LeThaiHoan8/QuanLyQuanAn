using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmDatBan : Form
	{
		#region khaibao 
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();
		public  string maBanToEdit = string.Empty; // Biến để lưu MABAN của bàn đang sửa
		private string maBanToDelete = string.Empty;
		private string maSanPhamToEdit = string.Empty; // Biến để lưu MASP của MÓN đang sửa
		private bool isLoadThongTinBanCalled = false;
		private bool GoiThongTinMon = false;
		private string MaOrderToEdit = null;
		private string MaHoaDonToEdit = null;
		private string MaNhanVienToEdit = null;

		private string selectedDanhMuc = null;

		public void setMaBan(string maBan) { this.maBanToEdit = maBan; }
		public string getMaBan() { return this.maBanToEdit; }

		#endregion

		public frmDatBan( string maBan)
		{
			setMaBan(maBan);
			getMaBan();
			InitializeComponent();
		}

		private void frmDatBan_Load(object sender, EventArgs e)
		{
			txtMaban.Text = TangMa();
			txtMaban.Enabled = false;
			txtTongTien.Enabled = false;
			ketnoicsdl();

			loaddulieubanlenkhung();

			loadmenulenkhung();

			loadcombobox1(cmbSanPham);

			loadcombobox2(cmbNhanVien);

			LoadTenBanCu();

			LoadTenBanMoi();

			LoadGopBan1();

			LoadGopBan2();

			btnQuaylai.Visible = false;


		}

		#region hàm cơ bản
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

		private void loadcombobox1(ComboBox cmb)
		{
			try
			{

				String sql = "SELECT * FROM DANHMUC";

				// Tạo SqlDataAdapter để thực hiện truy vấn SQL
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				// Tạo DataTable để lưu dữ liệu
				DataTable dt = new DataTable();
				// Đổ dữ liệu vào DataTable từ SqlDataAdapter
				da.Fill(dt);

				// Gán DataTable làm nguồn dữ liệu cho ComboBox
				cmb.DataSource = dt;
				// Thiết lập cột dữ liệu sẽ được hiển thị trong ComboBox
				cmb.DisplayMember = dt.Columns["TENDANHMUC"].ToString();
				// Thiết lập cột dữ liệu chứa giá trị của ComboBox
				cmb.ValueMember = dt.Columns["MADANHMUC"].ToString();

				cmb.SelectedIndexChanged += cmb_SelectedIndexChanged; // Gán sự kiện
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng DANH MỤC SẢN PHẨM");
			}

		}

		private void loadcombobox2(ComboBox cmb)
		{
			try
			{

				String sql = "SELECT * FROM NHANVIEN";

				// Tạo SqlDataAdapter để thực hiện truy vấn SQL
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				// Tạo DataTable để lưu dữ liệu
				DataTable dt = new DataTable();
				// Đổ dữ liệu vào DataTable từ SqlDataAdapter
				da.Fill(dt);

				// Gán DataTable làm nguồn dữ liệu cho ComboBox
				cmb.DataSource = dt;
				// Thiết lập cột dữ liệu sẽ được hiển thị trong ComboBox
				cmb.DisplayMember = dt.Columns["TENNV"].ToString();
				// Thiết lập cột dữ liệu chứa giá trị của ComboBox
				cmb.ValueMember = dt.Columns["MANV"].ToString();

				
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng NHÂN VIÊN");
			}

		}

		//------------------------------------------------------------------------------
		//Tăng mã bàn
		private string TangMa()
		{

			string sql = "SELECT TOP 1 MABAN FROM BAN " +
						 "WHERE MABAN LIKE 'B%' " +
						 "ORDER BY MABAN DESC";


			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMa = result.ToString();


					if (maxMa.StartsWith("B") && int.TryParse(maxMa.Substring(1), out int maxNumber))
					{

						maxNumber += 1;
						return "B" + maxNumber.ToString("D3");
					}
					else
					{

						return "B001";
					}
				}
				else
				{

					return "B001";
				}
			}
		}

		//tăng mã order món
		private string TangMaOrder()
		{

			string sql = "SELECT TOP 1 MAORDER FROM ORDER_MON " +
						 "WHERE MAORDER LIKE 'OD%' " +
						 "ORDER BY MAORDER DESC";


			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMaLop = result.ToString();


					if (maxMaLop.StartsWith("OD") && int.TryParse(maxMaLop.Substring(2), out int maxNumber))
					{

						maxNumber += 1;
						return "OD" + maxNumber.ToString("D3");
					}
					else
					{

						return "OD001";
					}
				}
				else
				{

					return "OD001";
				}
			}
		}

		//tăng mã hóa đơn
		private string TangMaHoaDon()
		{

			string sql = "SELECT TOP 1 MAHD FROM HOADON " +
						 "WHERE MAHD LIKE 'HD%' " +
						 "ORDER BY MAHD DESC";


			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMaLop = result.ToString();


					if (maxMaLop.StartsWith("HD") && int.TryParse(maxMaLop.Substring(2), out int maxNumber))
					{

						maxNumber += 1;
						return "HD" + maxNumber.ToString("D3");
					}
					else
					{

						return "HD001";
					}
				}
				else
				{

					return "HD001";
				}
			}
		}
		#endregion
		//------------------------------------------------------------------------------
		#region tất cả thao tác của bàn

		private void loaddulieubanlenkhung()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string sql = "SELECT MABAN, TENBAN, CHONGOI, TRANGTHAI FROM BAN";
			try
			{
				SqlCommand command = new SqlCommand(sql, con);
				SqlDataReader reader = command.ExecuteReader();

				flpTable.Controls.Clear(); // Xóa các nút cũ trong `FlowLayoutPanel`

				while (reader.Read())
				{
					// Lấy thông tin từ các cột trong bảng `BAN`
					string maBan = reader["MABAN"].ToString();
					string tenBan = reader["TENBAN"].ToString();
					int choNgoi = reader["CHONGOI"] != DBNull.Value ? (int)reader["CHONGOI"] : 0;
					string trangThai = reader["TRANGTHAI"].ToString();



					// Tạo nút đại diện cho mỗi bàn
					Button btn = new Button();
					btn.TextAlign = ContentAlignment.TopLeft; // Canh chữ ở góc trên bên trái
					btn.Text = $"{maBan}\nChỗ ngồi: {choNgoi}\n{tenBan}\nTrạng thái: {(trangThai == "Trống" ? "Còn trống" : "Đã đặt")}";
					btn.Width = 100;
					btn.Height = 60;
					btn.Tag = maBan;

					


					//đặt màu nền của bàn
					if (trangThai == "Trống")
					{
						btn.BackColor = Color.LightGreen;
					}
					else if (trangThai == "Đã đặt")
					{
						btn.BackColor = Color.LightCoral;
					}


					// Sự kiện khi nhấn nút
					//btn.Click += (s, e) => MessageBox.Show($"Thông tin bàn {maBan}:\nTên bàn: {tenBan}\nChỗ ngồi: {choNgoi}\nTrạng thái: {trangThai}");//(s, e) => { ... } là biểu thức lambda
					//s : đại diện button, e : đối số chứa thông tin sự kiện

					// Sự kiện khi nhấn nút bàn
					btn.Click += (s, e) =>
					{
						//loaddulieuorder();
						if (!isLoadThongTinBanCalled) // Kiểm tra nếu hàm chưa được gọi
						{                                                                                                               //string matag = btn.Tag.ToString(); // Lấy mã bàn từ Tag
							loadthongtinban(maBan); // Gọi hàm để tải thông tin bàn
							loadDanhSachOrderLenListView(maBan);


							btn.Width = 300;
							btn.Height = 180;
							btnQuaylai.Visible = true;

							

							
							// Ẩn tất cả các nút bàn khác ngoại trừ nút bàn được click
							foreach (Control control in flpTable.Controls)
							{
								if (control is Button && control != btn)
								{
									control.Visible = false; // Ẩn các bàn khác	
								}
							}
							loadmenulenkhung();

							LoadTenBanCu();
							LoadTenBanMoi();

							LoadGopBan1();
							LoadGopBan2();

							// Lấy mã hóa đơn của bàn hiện tại
							string maHoaDon = null;
							string getMaHoaDonSql = "SELECT TOP 1 MAHD FROM HOADON h WHERE MABAN = @MABAN  " +
							"AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) ORDER BY MAHD DESC";

							try
							{
								SqlCommand getMaHoaDonCmd = new SqlCommand(getMaHoaDonSql, con);
								getMaHoaDonCmd.Parameters.AddWithValue("@MABAN", maBan);
								object result = getMaHoaDonCmd.ExecuteScalar();
								if (result != null)
								{
									maHoaDon = result.ToString();
								}
							}
							catch (Exception ex)
							{
								MessageBox.Show($"Không thể lấy mã hóa đơn cho bàn {maBan}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
								return;
							}

							// Gọi hàm để tải dữ liệu order với mã bàn và mã hóa đơn
							loaddulieuorder(maBan, maHoaDon);


						}
					};

					// Thêm nút vào FlowLayoutPanel
					flpTable.Controls.Add(btn);
					
				}

				reader.Close(); // Đóng DataReader
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể tải danh sách bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void loadthongtinban(string maBan)
		{
			// Kiểm tra kết nối cơ sở dữ liệu
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Tạo chuỗi SQL để lấy thông tin bàn
			string sqlSelect = "SELECT TENBAN, CHONGOI, TRANGTHAI FROM BAN WHERE MABAN = '" + maBan + "'";

			try
			{
				using (SqlCommand command = new SqlCommand(sqlSelect, con))
				{
					SqlDataReader reader = command.ExecuteReader();

					if (reader.Read()) // Nếu có dữ liệu trả về
					{
						// Lấy thông tin từ các cột
						string tenBan = reader["TENBAN"].ToString();
						int choNgoi = reader["CHONGOI"] != DBNull.Value ? (int)reader["CHONGOI"] : 0;
						string trangThai = reader["TRANGTHAI"].ToString();

						// Điền thông tin vào các ô nhập liệu

						txtMaban.Text = maBan;
						txtTenban.Text = tenBan;
						txtChongoi.Text = choNgoi.ToString();
						cmbTrangthai.SelectedItem = trangThai; // Chọn mục trong ComboBox

						// Lưu MABAN vào biến để sửa sau này
						maBanToEdit = maBan;
						maBanToDelete = maBan;

						/*setMaBan(maBan);
						getMaBan();*/
					}
					else
					{
						MessageBox.Show("Không tìm thấy bàn với MABAN: " + maBan, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}

					reader.Close(); // Đóng SqlDataReader
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải thông tin bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		//-------------------ORDER//-------------------	
		/*private void loaddulieuorder(string maBan)
		{

			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			
		

			// Truy vấn SQL để lấy thông tin đơn hàng và số lượng sản phẩm từ cột SOLUONG
			string sql = "SELECT o.MASP, s.TENMON, s.GIA, s.HINHANH, SUM(o.SOLUONG) AS SoLuongSP, " +
						 "b.TENBAN, b.CHONGOI, b.TRANGTHAI " +
						 "FROM ORDER_MON o " +
						 "JOIN BAN b ON o.MABAN = b.MABAN " +
						 "JOIN SANPHAM s ON o.MASP = s.MASP " +
						 "WHERE o.MABAN = @MABAN " +
						 "GROUP BY o.MASP, s.TENMON, s.GIA, s.HINHANH, b.TENBAN, b.CHONGOI, b.TRANGTHAI";


			try
			{
				SqlCommand command = new SqlCommand(sql, con);
				command.Parameters.AddWithValue("@MABAN", maBan);
				SqlDataReader reader = command.ExecuteReader();

				while (reader.Read())
				{
					string maSP = reader["MASP"].ToString();
					string tenMon = reader["TENMON"].ToString();
					float gia = reader["GIA"] != DBNull.Value ? Convert.ToSingle(reader["GIA"]) : 0;
					string hinhAnh = reader["HINHANH"].ToString();
					int soLuongOrder = reader["SoLuongSP"] != DBNull.Value ? Convert.ToInt32(reader["SoLuongSP"]) : 0;

					Panel panel = new Panel
					{

						//Location = new Point(0,200), 

						Width = 120,
						Height = 170,
						BorderStyle = BorderStyle.FixedSingle,
						Tag = maSP
					};

					PictureBox picBox = new PictureBox
					{
						Width = 100,
						Height = 100,
						ImageLocation = !string.IsNullOrEmpty(hinhAnh) && System.IO.File.Exists(hinhAnh) ? hinhAnh : null,
						SizeMode = PictureBoxSizeMode.StretchImage
					};
					if (picBox.ImageLocation == null)
					{
						continue; // Nếu không tìm thấy hình ảnh, bỏ qua sản phẩm này
					}

					Label lblName = new Label
					{
						Text = tenMon,
						Location = new Point(0, 0),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					Label lblPrice = new Label
					{
						Text = gia + " VND",
						Location = new Point(60, 0),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};					

					// Tạo NumericUpDown cho số lượng đơn hàng
					NumericUpDown nudSoLuong = new NumericUpDown
					{
						Minimum = 0,
						Maximum = 100, // Giá trị tối đa có thể thay đổi theo nhu cầu
						Value = soLuongOrder, // Gán số lượng sản phẩm từ truy vấn
						Location = new Point(60, 110),
						Width = 50
					};


					// Thêm các điều khiển vào panel
					panel.Controls.Add(lblName);
					panel.Controls.Add(lblPrice);
					panel.Controls.Add(picBox);
					//panel.Controls.Add(cmbSize);
					panel.Controls.Add(nudSoLuong); // Thêm NumericUpDown vào Panel

					flpTable.Controls.Add(panel);
				}

				reader.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể tải danh sách order: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
*/

		private void loaddulieuorder(string maBan, string maHoaDon)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Lấy mã hóa đơn mới nhất nếu không truyền mã hóa đơn vào
			if (string.IsNullOrEmpty(maHoaDon))
			{
				string getMaHoaDonSql = "SELECT TOP 1 MAHD FROM HOADON h WHERE MABAN = @MABAN  " +
					"AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) ORDER BY MAHD DESC";
				try
				{
					SqlCommand cmd = new SqlCommand(getMaHoaDonSql, con);
					cmd.Parameters.AddWithValue("@MABAN", maBan);

					object result = cmd.ExecuteScalar();
					if (result != null)
					{
						maHoaDon = result.ToString();
					}
					else
					{
						//MessageBox.Show("Không tìm thấy hóa đơn cho bàn này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi khi lấy mã hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}

			// Truy vấn để lấy thông tin đơn hàng từ mã hóa đơn
			/*string sql = "SELECT o.MASP, s.TENMON, s.GIA, s.HINHANH, SUM(o.SOLUONG) AS SoLuongSP, " +
						 "b.TENBAN, b.CHONGOI, b.TRANGTHAI " +
						 "FROM ORDER_MON o " +
						 "JOIN BAN b ON o.MABAN = b.MABAN " +
						 "JOIN SANPHAM s ON o.MASP = s.MASP " +
						 "WHERE o.MABAN = @MABAN AND o.MAHD = @MAHD " +
						 "GROUP BY o.MASP, s.TENMON, s.GIA, s.HINHANH, b.TENBAN, b.CHONGOI, b.TRANGTHAI";*/

			// Truy vấn để lấy thông tin đơn hàng từ mã hóa đơn và trạng thái hóa đơn là 'Chưa thanh toán'
			string sql = "SELECT o.MASP, s.TENMON, s.GIA, s.HINHANH, SUM(o.SOLUONG) AS SoLuongSP, " +
						 "b.TENBAN, b.CHONGOI, b.TRANGTHAI " +
						 "FROM ORDER_MON o " +
						 "JOIN BAN b ON o.MABAN = b.MABAN " +
						 "JOIN SANPHAM s ON o.MASP = s.MASP " +
						 "JOIN HOADON h ON o.MAHD = h.MAHD " + // Thêm điều kiện vào bảng HOADON
						 "WHERE o.MABAN = @MABAN AND o.MAHD = @MAHD AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) " +
						 "GROUP BY o.MASP, s.TENMON, s.GIA, s.HINHANH, b.TENBAN, b.CHONGOI, b.TRANGTHAI";


			try
			{
				SqlCommand command = new SqlCommand(sql, con);
				command.Parameters.AddWithValue("@MABAN", maBan);
				command.Parameters.AddWithValue("@MAHD", maHoaDon);

				SqlDataReader reader = command.ExecuteReader();

				

				while (reader.Read())
				{
					string maSP = reader["MASP"].ToString();
					string tenMon = reader["TENMON"].ToString();
					float gia = reader["GIA"] != DBNull.Value ? Convert.ToSingle(reader["GIA"]) : 0;
					string hinhAnh = reader["HINHANH"].ToString();
					int soLuongOrder = reader["SoLuongSP"] != DBNull.Value ? Convert.ToInt32(reader["SoLuongSP"]) : 0;

					Panel panel = new Panel
					{
						Width = 120,
						Height = 170,
						BorderStyle = BorderStyle.FixedSingle,
						Tag = maSP
					};

					PictureBox picBox = new PictureBox
					{
						Width = 100,
						Height = 100,
						ImageLocation = !string.IsNullOrEmpty(hinhAnh) && System.IO.File.Exists(hinhAnh) ? hinhAnh : null,
						SizeMode = PictureBoxSizeMode.StretchImage
					};
					if (picBox.ImageLocation == null)
					{
						continue; // Nếu không tìm thấy hình ảnh, bỏ qua sản phẩm này
					}

					Label lblName = new Label
					{
						Text = tenMon,
						Location = new Point(0, 0),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					Label lblPrice = new Label
					{
						Text = gia + " VND",
						Location = new Point(60, 0),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					NumericUpDown nudSoLuong = new NumericUpDown
					{
						Minimum = 0,
						Maximum = 100, // Giá trị tối đa có thể thay đổi theo nhu cầu
						Value = soLuongOrder,
						Location = new Point(60, 110),
						Width = 50
					};

					panel.Controls.Add(lblName);
					panel.Controls.Add(lblPrice);
					panel.Controls.Add(picBox);
					panel.Controls.Add(nudSoLuong);

					flpTable.Controls.Add(panel);
				}

				reader.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể tải danh sách order: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		/*public void loadthongtinorder(string maorder)
		{
			// Kiểm tra kết nối cơ sở dữ liệu
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Tạo chuỗi SQL để lấy thông tin đơn hàng dựa trên MAORDER
			string sqlChon = "SELECT o.MAORDER, o.MASP, o.MABAN, b.TENBAN, b.CHONGOI, b.TRANGTHAI, s.TENMON " +
							 "FROM ORDER_MON o " +
							 "JOIN BAN b ON o.MABAN = b.MABAN " +
							 "JOIN SANPHAM s ON o.MASP = s.MASP " +
							 "WHERE o.MAORDER = @MAORDER";

			try
			{
				using (SqlCommand command = new SqlCommand(sqlChon, con))
				{
					// Thêm tham số cho truy vấn
					command.Parameters.AddWithValue("@MAORDER", maorder);

					using (SqlDataReader reader = command.ExecuteReader())
					{
						if (reader.Read()) // Nếu có dữ liệu trả về
						{
							// Lấy thông tin từ các cột
							string masp = reader["MASP"].ToString();
							string tenSanPham = reader["TENMON"].ToString();
							string maBan = reader["MABAN"].ToString();
							string tenBan = reader["TENBAN"].ToString();
							int choNgoi = reader["CHONGOI"] != DBNull.Value ? (int)reader["CHONGOI"] : 0;
							string trangThai = reader["TRANGTHAI"].ToString();

							// Hiển thị thông tin đơn hàng
							MessageBox.Show($"Thông tin đơn hàng:\nMAORDER: {maorder}\nSản phẩm: {tenSanPham}\nBàn: {tenBan}\nChỗ ngồi: {choNgoi}\nTrạng thái: {trangThai}",
											"Thông tin đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							MessageBox.Show("Không tìm thấy đơn hàng với MAORDER: " + maorder, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải thông tin đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}*/

		//------------------------------------------------------------------------------
		//load cái bill lên listview 
		private void loadDanhSachOrderLenListView(string maBan)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Sửa truy vấn SQL để tính thành tiền bằng số lượng nhân với giá
			//câu truy vấn này ko có cột số lượng nên count từng cái order rồi cộng lại
			/*string sql = "SELECT o.MASP, s.TENMON, s.GIA, COUNT(o.MAORDER) AS SoLuong, " +
						 "(s.GIA) * COUNT(o.MAORDER) AS ThanhTien " +
						 "FROM ORDER_MON o " +
						 "JOIN SANPHAM s ON o.MASP = s.MASP " +
						 "WHERE o.MABAN = @MABAN " +
						 "GROUP BY o.MASP, s.TENMON, s.GIA"; // Nhóm theo mã sản phẩm, tên món và giá*/

			// Truy vấn SQL để lấy thông tin đơn hàng
			//này có cột số lượng nên đếm trên cột số lượng
			/*string sql = "SELECT o.MASP, s.TENMON, s.GIA, SUM(o.SOLUONG) AS SoLuong, " +
						 "SUM(o.SOLUONG * s.GIA) AS ThanhTien " +
						 "FROM ORDER_MON o " +
						 "JOIN SANPHAM s ON o.MASP = s.MASP " +
						 "WHERE o.MABAN = @MABAN " +
						 "GROUP BY o.MASP, s.TENMON, s.GIA"; // Nhóm theo mã sản phẩm, tên món và giá*/

			// Truy vấn SQL lấy danh sách order
			string sql = "SELECT o.MASP, s.TENMON, s.GIA, SUM(o.SOLUONG) AS SoLuong, " +
						 "SUM(o.SOLUONG * s.GIA) AS ThanhTien " +
						 "FROM ORDER_MON o " +
						 "JOIN BAN b ON o.MABAN = b.MABAN " +
						 "JOIN SANPHAM s ON o.MASP = s.MASP " +
						 "JOIN HOADON h ON o.MAHD = h.MAHD " +
						 "WHERE o.MABAN = @MABAN AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) " +
						 "GROUP BY o.MASP, s.TENMON, s.GIA";


			float tongTien = 0;

			try
			{
				using (SqlCommand command = new SqlCommand(sql, con))
				{
					command.Parameters.AddWithValue("@MABAN", maBan);

					using (SqlDataReader reader = command.ExecuteReader())
					{
						lsvBill.Items.Clear(); // Xóa các item cũ trong ListView

						while (reader.Read())
						{
							string maSP = reader["MASP"].ToString(); // Lấy mã sản phẩm
							string tenMon = reader["TENMON"].ToString();
							float gia = reader["GIA"] != DBNull.Value ? Convert.ToSingle(reader["GIA"]) : 0; // Chuyển đổi giá sang float
							string soLuong = reader["SoLuong"].ToString(); // Lấy số lượng
							float thanhTien = reader["ThanhTien"] != DBNull.Value ? Convert.ToSingle(reader["ThanhTien"]) : 0; // Lấy thành tiền

							// Tính tổng tiền
							tongTien += thanhTien;


							ListViewItem item = new ListViewItem(maSP); // Sử dụng mã sản phẩm làm item chính
							item.SubItems.Add(tenMon);
							item.SubItems.Add(gia.ToString("F2")); // Hiển thị giá với định dạng số thập phân
							item.SubItems.Add(soLuong); // Thêm số lượng vào subitem
							item.SubItems.Add(thanhTien.ToString("F2")); // Hiển thị thành tiền với định dạng số thập phân

							
							lsvBill.Items.Add(item); // Thêm item vào ListView

						}
						reader.Close();
						
						//định dạng tiền tệ là việt nam đồng
						CultureInfo culture = new CultureInfo("vi-VN");

						//Thread.CurrentThread.CurrentCulture = culture;

						// Hiển thị tổng tiền vào TextBox
						txtTongTien.Text = tongTien.ToString("C",culture); // Định dạng tổng tiền 
																		   //txtTongTien.Text = tongTien.ToString("F2"); chưa định dạng

						
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải danh sách order lên listview: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		//---------------------------------------Thao Tác Của Bàn---------------------------------------
		private void btnThem_Click(object sender, EventArgs e)
		{
			errorProvider1.Clear();
			string Ma = TangMa();
			string Ten = txtTenban.Text.Trim();
			string Chongoi = txtChongoi.Text;
			//string TrangThai = "";

			// Kiểm tra xem có giá trị nào được chọn từ ComboBox không
			if (cmbTrangthai.SelectedItem == null)
			{
				errorProvider1.SetError(cmbTrangthai, "Trạng thái không được trống");
				MessageBox.Show("Trạng thái không được trống!", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);

				return;
			}
			string TrangThai = cmbTrangthai.SelectedItem.ToString().Trim();


			//lệnh này thì cho phép null
			string sqlthem = "insert into BAN(MABAN,TENBAN,CHONGOI,TRANGTHAI) " +
				"values('" + Ma + "',N'" + Ten + "','" + Chongoi + "',N'" + TrangThai + "')";


			if (txtMaban.Text == "")
			{
				errorProvider1.SetError(txtMaban, "Mã bàn không được trống");
				MessageBox.Show("Mã bàn không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaban.Focus();
				return;
			}
			if (txtTenban.Text == "")
			{
				errorProvider1.SetError(txtTenban, "Tên bàn không được trống");
				MessageBox.Show("Tên bàn không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenban.Focus();
				return;
			}
			try
			{
				//Lệnh này tạo một đối tượng SqlCommand mới với câu lệnh SQL(sqlthem) và kết nối cơ sở dữ liệu(con).
				SqlCommand command = new SqlCommand(sqlthem, con);
				//Thực thi câu lệnh SQL và trả về số hàng bị ảnh hưởng
				command.ExecuteNonQuery();
				MessageBox.Show("Thêm thành công");
				loaddulieubanlenkhung();

				txtMaban.Text = TangMa();// Tạo mã lớp mới
			}
			catch
			{
				MessageBox.Show("Thêm thất bại");
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Mã bàn đang sửa: " + maBanToDelete); // Kiểm tra giá trị của maBanToEdit

			if (string.IsNullOrEmpty(maBanToDelete))
			{
				MessageBox.Show("Chưa chọn bàn để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			;
			string Ten = txtTenban.Text.Trim();
			string Chongoi = txtChongoi.Text;
			string TrangThai = cmbTrangthai.SelectedItem.ToString().Trim();

			// Lệnh SQL để sửa thông tin bàn
			string sqlsua = "UPDATE BAN SET TENBAN = N'" + Ten + "', CHONGOI = '" + Chongoi + "', TRANGTHAI = N'" + TrangThai + "' " +
				"WHERE MABAN = '" + maBanToDelete + "'";

			try
			{
				SqlCommand command = new SqlCommand(sqlsua, con);
				command.ExecuteNonQuery();
				MessageBox.Show("Sửa thành công");
				loaddulieubanlenkhung();

				isLoadThongTinBanCalled = false;
			}
			catch
			{
				MessageBox.Show("Sửa thất bại");
				txtMaban.Focus();
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string sqlxoa = "DELETE BAN WHERE MABAN = '" + maBanToDelete + "'";

			DialogResult dr = MessageBox.Show(" Có chắc chắn xóa bàn này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				try
				{
					SqlCommand command = new SqlCommand(sqlxoa, con);
					command.ExecuteNonQuery();
					MessageBox.Show("Xóa thành công");
					loaddulieubanlenkhung();

					isLoadThongTinBanCalled = false;
				}
				catch
				{
					MessageBox.Show("Xóa thất bại");
				}
			}
			else
				return;
		}

		private void btnQuaylai_Click(object sender, EventArgs e)
		{
			loaddulieubanlenkhung();
			//isLoadThongTinBanCalled = false;
			/*GoiThongTinMon = false;
			MessageBox.Show("biến gọi thông tin món ăn" + GoiThongTinMon);*/
		}

		#endregion
		//---------------------------------------Món ăn---------------------------------------
		#region load dữ liệu món ăn 

		private void loadmenulenkhung()
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string sqlthemmom = "SELECT MASP, TENMON, GIA, HINHANH FROM SANPHAM";

			// Nếu đã chọn danh mục, thêm điều kiện lọc
			if (!string.IsNullOrEmpty(selectedDanhMuc))
			{
				sqlthemmom += " WHERE MADANHMUC = @MADANHMUC";
			}

			try
			{
				SqlDataAdapter adapter = new SqlDataAdapter(sqlthemmom, con);

				// Thêm tham số lọc nếu cần
				if (!string.IsNullOrEmpty(selectedDanhMuc))
				{
					adapter.SelectCommand.Parameters.AddWithValue("@MADANHMUC", selectedDanhMuc);
				}

				DataTable dtMonAn = new DataTable();
				adapter.Fill(dtMonAn);

			
				flpMenu.Controls.Clear();// Xóa các nút cũ trong `FlowLayoutPanel`*/

				foreach (DataRow row in dtMonAn.Rows)
				{
					string maSP = row["MASP"].ToString();
					string tenMon = row["TENMON"].ToString();
					float gia = row["GIA"] != DBNull.Value ? Convert.ToSingle(row["GIA"]) : 0;
					string hinhAnh = row["HINHANH"].ToString();

					Panel panel = new Panel
					{
						Width = 120,
						Height = 150,
						BorderStyle = BorderStyle.FixedSingle,
						Tag = maSP // Lưu mã sản phẩm để dùng khi chọn món
					};

					// Kiểm tra đường dẫn ảnh hợp lệ trước khi gán cho PictureBox
					PictureBox picBox = new PictureBox
					{
						Width = 100,
						Height = 100,
						Location=new Point(0, 15),
						ImageLocation = !string.IsNullOrEmpty(hinhAnh) && System.IO.File.Exists(hinhAnh) ? hinhAnh : null,
						SizeMode = PictureBoxSizeMode.StretchImage
					};
					if (picBox.ImageLocation == null)
					{
						//return;
						// Đặt hình ảnh mặc định nếu không tìm thấy ảnh
						//picBox.Image = Properties.Resources.DefaultImage; // Thay DefaultImage bằng hình ảnh mặc định trong tài nguyên của bạn

						// Nếu không có ảnh thì tiếp tục vòng lặp
						continue;
					}

					Label lblName = new Label
					{
						Text = tenMon,
						Location = new Point(0, 0),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					Label lblPrice = new Label
					{
						Text = gia + " VND",
						Location = new Point(0, 120),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					panel.Controls.Add(lblName);
					panel.Controls.Add(lblPrice);
					panel.Controls.Add(picBox);				

					flpMenu.Controls.Add(panel);

					if (!isLoadThongTinBanCalled) //chưa xử lý
					{					
						panel.Click += (s, e) =>
						{
							MessageBox.Show("Sản phẩm đã được chọn ");
							string matag = panel.Tag.ToString(); // Lấy mã sản phẩm từ Tag
							loadthongtinmon(matag); // Gọi hàm để tải thông tin sản phẩm
							/*GoiThongTinMon = true;
							MessageBox.Show("biến gọi thông tin món ăn" + GoiThongTinMon);*/
						};
					}
				}

			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể tải danh sách món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void loadthongtinmon(string maSP)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string sqlSelect = "SELECT TENMON, GIA, MOTA, HINHANH FROM SANPHAM WHERE MASP = @MASP";
			try
			{
				SqlDataAdapter adapter = new SqlDataAdapter(sqlSelect, con);
				adapter.SelectCommand.Parameters.AddWithValue("@MASP", maSP);

				DataTable dtSanPham = new DataTable();
				adapter.Fill(dtSanPham);

				if (dtSanPham.Rows.Count > 0)
				{
					DataRow row = dtSanPham.Rows[0];
					string tenMon = row["TENMON"].ToString();
					float gia = row["GIA"] != DBNull.Value ? Convert.ToSingle(row["GIA"]) : 0;
					maSanPhamToEdit = maSP; // Lưu mã sản phẩm để sử dụng khi thêm vào ORDER_MON
				}
				else
				{
					MessageBox.Show("Không tìm thấy sản phẩm với MASP: " + maSP, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải thông tin món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion
		//------------------------------------------------------------------------------
		//---------------------------------------Thao Tác Của Món Ăn---------------------------------------
		//------------------------------------------------------------------------------
		#region thao tác của món ăn và hóa đơn

		private void btnThemmon_Click(object sender, EventArgs e)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (maBanToEdit == null)
			{
				MessageBox.Show("Chưa chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			string maBan = maBanToEdit;

			if (maSanPhamToEdit == null)
			{
				MessageBox.Show("Chưa chọn món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			string maSP = maSanPhamToEdit;

			try
			{


				//string checkSql = "SELECT MAORDER, SOLUONG FROM ORDER_MON WHERE MABAN = @MABAN AND MASP = @MASP";
				string checkSql = "SELECT o.MAORDER, o.SOLUONG FROM ORDER_MON o,hoadon h " +
					"WHERE o.MAHD=H.MAHD AND O.MABAN =  @MABAN AND O.MASP =@MASP " +
					"AND h.TRANGTHAI= N'Chưa thanh toán'";
				string maOrder;
				int soLuongHienTai = 0;

				using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
				{
					checkCmd.Parameters.AddWithValue("@MABAN", maBan);
					checkCmd.Parameters.AddWithValue("@MASP", maSP);

					using (SqlDataReader reader = checkCmd.ExecuteReader())
					{
						if (reader.Read())
						{
							// Nếu tìm thấy bàn và sản phẩm đã tồn tại, dùng mã MAORDER cũ
							maOrder = reader["MAORDER"].ToString();
							soLuongHienTai = Convert.ToInt32(reader["SOLUONG"]);
							MaOrderToEdit = maOrder; // Dùng lại MAORDER cũ
						}
						else
						{
							// Nếu không tìm thấy, tạo mới MAORDER
							maOrder = TangMaOrder();
							MaOrderToEdit = maOrder; // Lưu lại mã mới
						}
					}
				}

				if (soLuongHienTai > 0)
				{
					// Nếu tồn tại, cập nhật số lượng
					string updateSql = "UPDATE ORDER_MON SET SOLUONG = @SOLUONG WHERE MAORDER = @MAORDER";
					using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
					{
						updateCmd.Parameters.AddWithValue("@SOLUONG", soLuongHienTai + 1); // Tăng số lượng
						updateCmd.Parameters.AddWithValue("@MAORDER", maOrder);
						updateCmd.ExecuteNonQuery();
					}
				}
				else
				{
					ThemHoaDon(maOrder, maBan);
					//ThemHoaDon(maBan);
					string MaHoaDon=MaHoaDonToEdit;
					// Nếu không tồn tại, thêm mới
					string insertSql = "INSERT INTO ORDER_MON (MAORDER, MASP, MABAN, SOLUONG,MAHD) VALUES (@MAORDER, @MASP, @MABAN, @SOLUONG,@MaHoaDon)";
					using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
					{
						insertCmd.Parameters.AddWithValue("@MAORDER", maOrder);
						insertCmd.Parameters.AddWithValue("@MASP", maSP);
						insertCmd.Parameters.AddWithValue("@MABAN", maBan);
						insertCmd.Parameters.AddWithValue("@SOLUONG", 1); // Mặc định số lượng là 1
						insertCmd.Parameters.AddWithValue("@MaHoaDon", MaHoaDon); 
						insertCmd.ExecuteNonQuery();
					}
				}


				/*if (maOrder == null)
				{
					// Nếu không tồn tại, tạo mã order mới và thêm sản phẩm vào
					maOrder = TangMaOrder();
					ThemHoaDon(maOrder, maBan);
					//ThemHoaDon(maBan);
					string MaHoaDon=MaHoaDonToEdit;
					string insertSql = "INSERT INTO ORDER_MON (MAORDER, MASP, MABAN, SOLUONG,MAHD) VALUES (@MAORDER, @MASP, @MABAN, @SOLUONG,@MaHoaDon)";
					using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
					{
						insertCmd.Parameters.AddWithValue("@MAORDER", maOrder);
						insertCmd.Parameters.AddWithValue("@MASP", maSP);
						insertCmd.Parameters.AddWithValue("@MABAN", maBan);
						insertCmd.Parameters.AddWithValue("@SOLUONG", 1); // Mặc định số lượng là 1
						insertCmd.Parameters.AddWithValue("@MaHoaDon", MaHoaDon);
						insertCmd.ExecuteNonQuery();
					}
				}
				else
				{
					// Nếu tồn tại, cập nhật số lượng
					string updateSql = "UPDATE ORDER_MON SET SOLUONG = @SOLUONG WHERE MAORDER = @MAORDER";
					using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
					{
						updateCmd.Parameters.AddWithValue("@SOLUONG", soLuongHienTai + 1); // Tăng số lượng
						updateCmd.Parameters.AddWithValue("@MAORDER", maOrder);
						updateCmd.ExecuteNonQuery();
					}
				}*/

				// Cập nhật trạng thái bàn
				string sqlKiemTraSoLuong = "SELECT COUNT(*) FROM ORDER_MON WHERE MABAN = @MABAN AND MASP IS NOT NULL";
				using (SqlCommand cmdKiemTraSoLuong = new SqlCommand(sqlKiemTraSoLuong, con))
				{
					cmdKiemTraSoLuong.Parameters.AddWithValue("@MABAN", maBan);
					int soLuongConLai = (int)cmdKiemTraSoLuong.ExecuteScalar();

					// Nếu bàn có món thì đổi trạng thái và màu sắc
					string sqlCapNhatTrangThai = "UPDATE BAN SET TRANGTHAI = N'Đã đặt' WHERE MABAN = @MABAN";
					if (soLuongConLai > 0)
					{
						using (SqlCommand cmdCapNhatTrangThai = new SqlCommand(sqlCapNhatTrangThai, con))
						{
							cmdCapNhatTrangThai.Parameters.AddWithValue("@MABAN", maBan);
							cmdCapNhatTrangThai.ExecuteNonQuery();
						}
					}

					// Cập nhật giao diện cho bàn
					foreach (Control control in flpTable.Controls)
					{
						if (control is Button btn && btn.Tag?.ToString() == maBan)
						{
							btn.BackColor = soLuongConLai > 0 ? Color.LightCoral : Color.LightGreen;
							btn.PerformClick();
							break;
						}
					}
				}


				// Cập nhật giao diện
				
				loadDanhSachOrderLenListView(maBan);
				loaddulieubanlenkhung();
				ThemHoaDon(maOrder, maBan);
				//ThemHoaDon(maBan);

				// Cập nhật trạng thái bàn
				foreach (Control control in flpTable.Controls)
				{
					if (control is Button btn && btn.Tag?.ToString() == maBan)
					{
						btn.BackColor = Color.LightCoral;
						btn.PerformClick();
						break;
					}
				}

				MessageBox.Show("Thêm món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnSuamon_Click(object sender, EventArgs e)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (maBanToEdit == null)
			{
				MessageBox.Show("Chưa chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string maBan = maBanToEdit;

			
			try
			{
				// Lặp qua các panel trong `flpTable` để tìm các sản phẩm đã sửa
				foreach (Control control in flpTable.Controls)
				{
					if (control is Panel panel && panel.Tag != null)
					{
						string maSP = panel.Tag.ToString();

						// Tìm `NumericUpDown` chứa số lượng sản phẩm trong panel
						NumericUpDown nudSoLuong = panel.Controls.OfType<NumericUpDown>().FirstOrDefault();
						if (nudSoLuong != null)
						{
							int soLuongMoi = (int)nudSoLuong.Value;

							// Kiểm tra số lượng sản phẩm hiện tại trong CSDL
							int soLuongHienTai = 0;
							//string selectSql = "SELECT SOLUONG FROM ORDER_MON WHERE MABAN = @MABAN AND MASP = @MASP";
							string selectSql = "SELECT  o.SOLUONG FROM ORDER_MON o,hoadon h " +
								"WHERE o.MAHD=H.MAHD AND O.MABAN =  @MABAN AND O.MASP =@MASP " +
								"AND h.TRANGTHAI= N'Chưa thanh toán'";
							using (SqlCommand selectCmd = new SqlCommand(selectSql, con))
							{
								selectCmd.Parameters.AddWithValue("@MABAN", maBan);
								selectCmd.Parameters.AddWithValue("@MASP", maSP);
								object result = selectCmd.ExecuteScalar();
								soLuongHienTai = result != null ? Convert.ToInt32(result) : 0;
							}

							// So sánh số lượng mới và cập nhật nếu cần
							if (soLuongMoi > soLuongHienTai)
							{
								// Tăng số lượng sản phẩm
								int soLuongThem = soLuongMoi - soLuongHienTai;
								string updateSql = "UPDATE ORDER_MON SET SOLUONG = SOLUONG + @SoLuongThem WHERE MABAN = @MABAN AND MASP = @MASP";
								using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
								{
									updateCmd.Parameters.AddWithValue("@SoLuongThem", soLuongThem);
									updateCmd.Parameters.AddWithValue("@MABAN", maBan);
									updateCmd.Parameters.AddWithValue("@MASP", maSP);
									updateCmd.ExecuteNonQuery();
								}
							}
							else if (soLuongMoi < soLuongHienTai)
							{
								// Giảm số lượng sản phẩm
								int soLuongGiam = soLuongHienTai - soLuongMoi;
								string updateSql = "UPDATE ORDER_MON SET SOLUONG = SOLUONG - @SoLuongGiam WHERE MABAN = @MABAN AND MASP = @MASP";
								
								using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
								{
									updateCmd.Parameters.AddWithValue("@SoLuongGiam", soLuongGiam);
									updateCmd.Parameters.AddWithValue("@MABAN", maBan);
									updateCmd.Parameters.AddWithValue("@MASP", maSP);
									updateCmd.ExecuteNonQuery();
								}
							}

							// Xóa sản phẩm nếu số lượng bằng 0
							if (soLuongMoi == 0)
							{
								string deleteSql = "DELETE FROM ORDER_MON WHERE MABAN = @MABAN AND MASP = @MASP";
								using (SqlCommand deleteCmd = new SqlCommand(deleteSql, con))
								{
									deleteCmd.Parameters.AddWithValue("@MABAN", maBan);
									deleteCmd.Parameters.AddWithValue("@MASP", maSP);
									deleteCmd.ExecuteNonQuery();
								}
							}
						}
					}
				}
				loaddulieubanlenkhung();
			
				// Cập nhật lại danh sách order và giao diện sau khi sửa
				loadDanhSachOrderLenListView(maBan);
				ThemHoaDon(MaOrderToEdit, maBan);
				//ThemHoaDon(maBan);

				foreach (Control control in flpTable.Controls)
				{
					if (control is Button btn && btn.Tag?.ToString() == maBan)
					{
						btn.BackColor = Color.LightCoral;
						btn.PerformClick();
						break;
					}
				}

				

				MessageBox.Show("Cập nhật món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi sửa món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnXoamon_Click(object sender, EventArgs e)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (maBanToEdit == null)
			{
				MessageBox.Show("Chưa chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			string maBan = maBanToEdit;

			if (maSanPhamToEdit == null)
			{
				MessageBox.Show("Chưa chọn món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			string maSP = maSanPhamToEdit;

			// Kiểm tra nếu có order tương ứng
			string sqlCheckOrder = "SELECT o.MAORDER, o.SOLUONG FROM ORDER_MON o,hoadon h " +
					"WHERE o.MAHD=H.MAHD AND O.MABAN =  @MABAN AND O.MASP =@MASP " +
					"AND h.TRANGTHAI= N'Chưa thanh toán'";

			string SqlUpdateTrangThaiBan = "UPDATE BAN SET TRANGTHAI = N'Trống' WHERE MABAN = @maBan";

			try
			{
				// Kiểm tra có tồn tại đơn hàng tương ứng
				SqlCommand checkCmd = new SqlCommand(sqlCheckOrder, con);
				checkCmd.Parameters.AddWithValue("@maBan", maBan);
				checkCmd.Parameters.AddWithValue("@maSP", maSP);
				object result = checkCmd.ExecuteScalar();

				if (result != null)
				{
					string maOrderToEdit = result.ToString();

					// Xóa 1 bản ghi trong ORDER_MON (chỉ xóa sản phẩm cụ thể)
					string sqlDelete = "DELETE FROM ORDER_MON WHERE MABAN = @maBan AND MASP = @maSP AND MAORDER = @maOrder";
					SqlCommand deleteCmd = new SqlCommand(sqlDelete, con);
					deleteCmd.Parameters.AddWithValue("@maBan", maBan);
					deleteCmd.Parameters.AddWithValue("@maSP", maSP);
					deleteCmd.Parameters.AddWithValue("@maOrder", maOrderToEdit);

					int rowsAffected = deleteCmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						// Gọi lại hàm ThemHoaDon để cập nhật lại tổng tiền trong hóa đơn


						// Cập nhật giao diện
						loadDanhSachOrderLenListView(maBan);
						loaddulieubanlenkhung();
						ThemHoaDon(maOrderToEdit, maBan);
						//ThemHoaDon(maBan);

						// Cập nhật trạng thái bàn
						/*	foreach (Control control in flpTable.Controls)
							{
								if (control is Button btn && btn.Tag?.ToString() == maBan)
								{
									btn.BackColor = Color.LightCoral;
									btn.PerformClick();
									break;
								}
							}*/

						// Kiểm tra xem có còn món trong ORDER_MON cho bàn này không
						string sqlCheckSoLuongConLaiOrder = "SELECT COUNT(*) FROM ORDER_MON WHERE MABAN = @maBan AND MASP IS NOT NULL";

						SqlCommand checkSoLuongConLaiOrder = new SqlCommand(sqlCheckSoLuongConLaiOrder, con);
						checkSoLuongConLaiOrder.Parameters.AddWithValue("@maBan", maBan);
						int SoLuongConLaiOrder = (int)checkSoLuongConLaiOrder.ExecuteScalar();

						// Cập nhật trạng thái của bàn nếu không còn món
						if (SoLuongConLaiOrder == 0)
						{
							SqlCommand updateCmd = new SqlCommand(SqlUpdateTrangThaiBan, con);
							updateCmd.Parameters.AddWithValue("@maBan", maBan);
							updateCmd.ExecuteNonQuery();
						}

						MessageBox.Show("Xóa món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);



						foreach (Control control in flpTable.Controls)
						{
							if (control is Button btn && btn.Tag?.ToString() == maBan)
							{
								btn.BackColor = SoLuongConLaiOrder == 0 ? Color.LightGreen : Color.LightCoral;
								btn.PerformClick();
								break;
							}
						}



					}
					else
					{
						MessageBox.Show("Không thể xóa món!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				else
				{
					MessageBox.Show("Không tìm thấy đơn hàng tương ứng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi xóa món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		private void ThemHoaDon(string maOrder, string maban)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			float tongTien = 0;

			foreach (ListViewItem item in lsvBill.Items)
			{
				float thanhTien = float.Parse(item.SubItems[4].Text);
				tongTien += thanhTien;
			}

			string MaNV = cmbNhanVien.SelectedValue.ToString().Trim();
			

			if (cmbNhanVien.Text == "")
			{
				errorProvider1.SetError(cmbNhanVien, "Nhân viên không được trống");
				MessageBox.Show("Nhân viên không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				cmbNhanVien.Focus();
				return;
			}

			try
			{
				// Kiểm tra nếu đã có hóa đơn
				//string checkSql = "SELECT MAHD FROM HOADON WHERE MABAN = @MABAN"; //TÌm tất cả hóa đơn trong 1 bàn
				//string checkSql = "SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @MABAN"; //tìm hóa đơn đầu tiên
				//string checkSql = "SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @MABAN ORDER BY MAHD DESC"; //hóa đơn cuối cùng

				string checkSql = "SELECT TOP 1 MAHD FROM HOADON h WHERE MABAN = @MABAN  AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) ORDER BY MAHD DESC";
				using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
				{
					checkCmd.Parameters.AddWithValue("@MABAN", maban);
					object result = checkCmd.ExecuteScalar();

					//nếu đã có hóa đơn trong bàn
					if (result != null)
					{
						MaHoaDonToEdit = result.ToString();
						SuaHoaDon(MaHoaDonToEdit, tongTien);
					}
					else //chưa có hóa đơn nào
					{
						// Tạo hóa đơn mới
						MaHoaDonToEdit = TangMaHoaDon();
						string insertSql = "INSERT INTO HOADON (MAHD, NGAY, TONGTIEN,MANV , MABAN,TRANGTHAI) VALUES (@MAHD, @NGAY, @TONGTIEN,@MANV, @MABAN,@TRANGTHAI)";
						using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
						{
							insertCmd.Parameters.AddWithValue("@MAHD", MaHoaDonToEdit);
							insertCmd.Parameters.AddWithValue("@NGAY", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
							insertCmd.Parameters.AddWithValue("@TONGTIEN", tongTien);
							insertCmd.Parameters.AddWithValue("@MANV", MaNV);
							insertCmd.Parameters.AddWithValue("@MABAN", maban);
							insertCmd.Parameters.AddWithValue("@TRANGTHAI", "Chưa thanh toán");
							insertCmd.ExecuteNonQuery();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

			/*	private void ThemHoaDon(string maban)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			float tongTien = 0;

			foreach (ListViewItem item in lsvBill.Items)
			{
				float thanhTien = float.Parse(item.SubItems[4].Text);
				tongTien += thanhTien;
			}

			string MaNV = cmbNhanVien.SelectedValue.ToString().Trim();
			if (cmbNhanVien.Text == "")
			{
				errorProvider1.SetError(cmbNhanVien, "Nhân viên không được trống");
				MessageBox.Show("Nhân viên không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				cmbNhanVien.Focus();
				return;
			}

			try
			{
				// Kiểm tra nếu đã có hóa đơn
				//string checkSql = "SELECT MAHD FROM HOADON WHERE MABAN = @MABAN"; //TÌm tất cả hóa đơn trong 1 bàn
				//string checkSql = "SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @MABAN"; //tìm hóa đơn đầu tiên
				//string checkSql = "SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @MABAN ORDER BY MAHD DESC"; //hóa đơn cuối cùng

				string checkSql = "SELECT TOP 1 MAHD FROM HOADON h WHERE MABAN = @MABAN  AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) ORDER BY MAHD DESC";
				using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
				{
					checkCmd.Parameters.AddWithValue("@MABAN", maban);
					object result = checkCmd.ExecuteScalar();

					//nếu đã có hóa đơn trong bàn
					if (result != null)
					{
						MaHoaDonToEdit = result.ToString();
						SuaHoaDon(MaHoaDonToEdit, tongTien);
					}
					else //chưa có hóa đơn nào
					{
						// Tạo hóa đơn mới
						MaHoaDonToEdit = TangMaHoaDon();
						string insertSql = "INSERT INTO HOADON (MAHD, NGAY, TONGTIEN,MANV , MABAN,TRANGTHAI) VALUES (@MAHD, @NGAY, @TONGTIEN,@MANV, @MABAN,@TRANGTHAI)";
						using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
						{
							insertCmd.Parameters.AddWithValue("@MAHD", MaHoaDonToEdit);
							insertCmd.Parameters.AddWithValue("@NGAY", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
							insertCmd.Parameters.AddWithValue("@TONGTIEN", tongTien);
							insertCmd.Parameters.AddWithValue("@MANV", MaNV);
							insertCmd.Parameters.AddWithValue("@MABAN", maban);
							insertCmd.Parameters.AddWithValue("@TRANGTHAI", "Chưa thanh toán");
							insertCmd.ExecuteNonQuery();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
*/

		private void SuaHoaDon(string maHD, float tongTien)
		{
			try
			{
				string updateSql = "UPDATE HOADON SET TONGTIEN = @TONGTIEN WHERE MAHD = @MAHD";
				using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
				{
					updateCmd.Parameters.AddWithValue("@TONGTIEN", tongTien);
					updateCmd.Parameters.AddWithValue("@MAHD", maHD);
					updateCmd.ExecuteNonQuery();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi sửa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	
		private void btnThanhtoan_Click(object sender, EventArgs e)
		{
			string maBan = this.getMaBan(); // Lấy mã bàn từ biến `maBanToEdit` hoặc hàm getter
			if (string.IsNullOrEmpty(maBan))
			{
				MessageBox.Show("Vui lòng chọn bàn trước khi in thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// Mở form in thanh toán
			InThanhToan frmInThanhToan = new InThanhToan(maBan);
			frmInThanhToan.ShowDialog();

			// Lấy mã hóa đơn của bàn hiện tại
			string maHoaDon = null;
			string getMaHoaDonSql = "SELECT TOP 1 MAHD FROM HOADON h WHERE MABAN = @MABAN  " +
							"AND (h.TRANGTHAI = N'Chưa thanh toán' OR h.TRANGTHAI IS NULL) ORDER BY MAHD DESC";

			try
			{
				SqlCommand getMaHoaDonCmd = new SqlCommand(getMaHoaDonSql, con);
				getMaHoaDonCmd.Parameters.AddWithValue("@MABAN", maBan);
				object result = getMaHoaDonCmd.ExecuteScalar();

				if (result != null)
				{
					maHoaDon = result.ToString();
				}
				else
				{
					MessageBox.Show("Không tìm thấy mã hóa đơn cho bàn này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Không thể lấy mã hóa đơn cho bàn {maBan}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			// Cập nhật trạng thái của hóa đơn
			try
			{
				string updateSql = "UPDATE HOADON SET TRANGTHAI = 'Đã thanh toán' WHERE MAHD = @MAHD";
				using (SqlCommand updateCmd = new SqlCommand(updateSql, con))
				{
					updateCmd.Parameters.AddWithValue("@MAHD", maHoaDon);
					updateCmd.ExecuteNonQuery();
				}
				//loaddulieuorder(maBan, maHoaDon);
				//loaddulieubanlenkhung();
				//ThemHoaDon(null, maBan);

				// Cập nhật trạng thái bàn
				/*foreach (Control control in flpTable.Controls)
				{
					if (control is Button btn && btn.Tag?.ToString() == maBan)
					{
						btn.BackColor = Color.LightCoral;
						btn.PerformClick();
						break;
					}
				}*/
				MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi thanh toán hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			try
			{
				// Kiểm tra xem có còn món trong ORDER_MON cho bàn này không
				string SqlUpdateTrangThaiBan = "UPDATE BAN SET TRANGTHAI = N'Trống' WHERE MABAN = @maBan";

				//string sqlCheckSoLuongConLaiOrder = "SELECT COUNT(*) FROM ORDER_MON WHERE MABAN = @maBan AND MASP IS NOT NULL";

				string sqlCheckSoLuongConLaiOrder = " SELECT COUNT(*) FROM ORDER_MON o,HOADON h WHERE o.MAHD=h.MAHD and o.MABAN =@maBan and h.TRANGTHAI = N'Chưa thanh toán' ";
				SqlCommand checkSoLuongConLaiOrder = new SqlCommand(sqlCheckSoLuongConLaiOrder, con);
				checkSoLuongConLaiOrder.Parameters.AddWithValue("@maBan", maBan);
				int SoLuongConLaiOrder = (int)checkSoLuongConLaiOrder.ExecuteScalar();

				// Cập nhật trạng thái của bàn nếu không còn món
				if (SoLuongConLaiOrder == 0)
				{
					SqlCommand updateCmd = new SqlCommand(SqlUpdateTrangThaiBan, con);
					updateCmd.Parameters.AddWithValue("@maBan", maBan);
					updateCmd.ExecuteNonQuery();
				}

				loaddulieubanlenkhung();


				foreach (Control control in flpTable.Controls)
				{
					if (control is Button btn && btn.Tag?.ToString() == maBan)
					{
						btn.BackColor = SoLuongConLaiOrder == 0 ? Color.LightGreen : Color.LightCoral;
						btn.PerformClick();
						break;
					}
				}
			}
			catch
			{
				return;
			}

			

		}

		#endregion

		//------------------------------------------------------------------------------

		#region hàm về load menu món ăn theo loại

		private void cmbSanPham_Click(object sender, EventArgs e)
		{

		}
		private void cmbSanPham_SelectedIndexChanged(object sender, EventArgs e)
		{
			
		}

		private void cmb_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox cmb = sender as ComboBox;
			if (cmb != null)
			{
				selectedDanhMuc = cmb.SelectedValue.ToString();
				loadmenulenkhung(); 
			}
		}
	
		private void btnTatCa_Click(object sender, EventArgs e)
		{
			try
			{
				// Thay đổi truy vấn mặc định
				string sqlTatCa = "SELECT MASP, TENMON, GIA, HINHANH FROM SANPHAM";

				// Gọi hàm loadmenulenkhung nhưng ghi đè truy vấn bằng cách sử dụng SQL này
				LoadDataToMenu(sqlTatCa);

				
				cmbSanPham.Text = "";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tải tất cả sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Hàm phụ để tải dữ liệu từ SQL cụ thể
		private void LoadDataToMenu(string sql)
		{
			if (con == null || con.State != ConnectionState.Open)
			{
				MessageBox.Show("Chưa kết nối cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
				DataTable dtMonAn = new DataTable();
				adapter.Fill(dtMonAn);

				// Xóa dữ liệu cũ trên menu
				flpMenu.Controls.Clear();

				// Tạo các panel cho từng sản phẩm
				foreach (DataRow row in dtMonAn.Rows)
				{
					string maSP = row["MASP"].ToString();
					string tenMon = row["TENMON"].ToString();
					float gia = row["GIA"] != DBNull.Value ? Convert.ToSingle(row["GIA"]) : 0;
					string hinhAnh = row["HINHANH"].ToString();

					Panel panel = new Panel
					{
						Width = 120,
						Height = 150,
						BorderStyle = BorderStyle.FixedSingle,
						Tag = maSP // Lưu mã sản phẩm
					};

					// Kiểm tra đường dẫn ảnh hợp lệ trước khi gán cho PictureBox
					PictureBox picBox = new PictureBox
					{
						Width = 100,
						Height = 100,
						Location = new Point(0, 15),
						ImageLocation = !string.IsNullOrEmpty(hinhAnh) && System.IO.File.Exists(hinhAnh) ? hinhAnh : null,
						SizeMode = PictureBoxSizeMode.StretchImage
					};
					if (picBox.ImageLocation == null)
					{
						//return;
						// Đặt hình ảnh mặc định nếu không tìm thấy ảnh
						//picBox.Image = Properties.Resources.DefaultImage; // Thay DefaultImage bằng hình ảnh mặc định trong tài nguyên của bạn

						// Nếu không có ảnh thì tiếp tục vòng lặp
						continue;
					}

					Label lblName = new Label
					{
						Text = tenMon,
						Location = new Point(0, 0),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					Label lblPrice = new Label
					{
						Text = gia + " VND",
						Location = new Point(0, 120),
						AutoSize = true,
						BackColor = Color.White,
						ForeColor = Color.Black
					};

					panel.Controls.Add(lblName);
					panel.Controls.Add(lblPrice);
					panel.Controls.Add(picBox);

					// Sự kiện click vào panel để lấy thông tin
					panel.Click += (s, e) =>
					{
						MessageBox.Show("Sản phẩm đã được chọn ");
						string matag = panel.Tag.ToString(); // Lấy mã sản phẩm từ Tag
						loadthongtinmon(matag); // Gọi hàm để tải thông tin sản phẩm
					};

					flpMenu.Controls.Add(panel);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Không thể tải danh sách món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion

		//------------------------------------------------------------------------------

		#region Chuyển bàn

		// Hàm tải danh sách bàn cũ (đang có người) vào ComboBox
		void LoadTenBanCu()
		{
			string lenh = @"SELECT MABAN, TENBAN FROM BAN WHERE TRANGTHAI = N'Đã đặt' ";
			using (SqlConnection conn = new SqlConnection(chuoiketnoi))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(lenh, conn);
				SqlDataReader reader = cmd.ExecuteReader();

				// Xóa dữ liệu cũ trong ComboBox
				cbbOldTable.Items.Clear();

				while (reader.Read())
				{
					// Thêm tên bàn vào ComboBox với giá trị là MABAN
					cbbOldTable.Items.Add(new KeyValuePair<string, string>(reader["MABAN"].ToString(), reader["TENBAN"].ToString()));
				}

				conn.Close();
			}

			// Thiết lập DisplayMember và ValueMember cho ComboBox
			cbbOldTable.DisplayMember = "Value"; // Hiển thị tên bàn
			cbbOldTable.ValueMember = "Key";    // Lưu mã bàn
		}

		// Hàm tải danh sách bàn mới (đang trống) vào ComboBox
		void LoadTenBanMoi()
		{
			string lenh = @"SELECT MABAN, TENBAN FROM BAN WHERE TRANGTHAI = N'Trống' ";
			using (SqlConnection conn = new SqlConnection(chuoiketnoi))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(lenh, conn);
				SqlDataReader reader = cmd.ExecuteReader();

				// Xóa dữ liệu cũ trong ComboBox
				cbbNewTable.Items.Clear();

				while (reader.Read())
				{
					// Thêm tên bàn vào ComboBox với giá trị là MABAN
					cbbNewTable.Items.Add(new KeyValuePair<string, string>(reader["MABAN"].ToString(), reader["TENBAN"].ToString()));
				}

				conn.Close();
			}

			// Thiết lập DisplayMember và ValueMember cho ComboBox
			cbbNewTable.DisplayMember = "Value"; // Hiển thị tên bàn
			cbbNewTable.ValueMember = "Key";    // Lưu mã bàn
		}

		// Hàm thực hiện chuyển bàn
		private void ChuyenBan(string maBanCu, string maBanMoi)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(chuoiketnoi))
				{
					conn.Open();

					// Cập nhật trạng thái bàn
					string capNhatTrangThai = @"UPDATE BAN  SET TRANGTHAI = 
				CASE 
                    WHEN MABAN = @OldMABan THEN N'Trống' 
                    WHEN MABAN = @NewMABan THEN N'Đã đặt' 
                END
                WHERE MABAN IN (@OldMABan, @NewMABan)";
					using (SqlCommand cmd = new SqlCommand(capNhatTrangThai, conn))
					{
						cmd.Parameters.AddWithValue("@OldMABan", maBanCu);
						cmd.Parameters.AddWithValue("@NewMABan", maBanMoi);
						cmd.ExecuteNonQuery();
					}

					// Cập nhật mã bàn trong bảng hóa đơn
					string capNhatHoaDon = @"UPDATE HOADON  SET MABAN = @NewMABan 
						 WHERE MABAN = @OldMABan AND TRANGTHAI = N'Chưa thanh toán'  ";
					using (SqlCommand cmd = new SqlCommand(capNhatHoaDon, conn))
					{
						cmd.Parameters.AddWithValue("@OldMABan", maBanCu);
						cmd.Parameters.AddWithValue("@NewMABan", maBanMoi);
						cmd.ExecuteNonQuery();
					}

					// Cập nhật mã bàn trong bảng ORDER_MON
					string capNhatOrderMon = @"
					UPDATE ORDER_MON 
					SET MABAN = @NewMABan 
					WHERE MABAN = @OldMABan";
					using (SqlCommand cmd = new SqlCommand(capNhatOrderMon, conn))
					{
						cmd.Parameters.AddWithValue("@OldMABan", maBanCu);
						cmd.Parameters.AddWithValue("@NewMABan", maBanMoi);
						cmd.ExecuteNonQuery();
					}


					conn.Close();
				}

				// Cập nhật giao diện
				loaddulieubanlenkhung();
				LoadTenBanCu();
				LoadTenBanMoi();

				MessageBox.Show("Chuyển bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi chuyển bàn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Xử lý sự kiện khi nhấn nút chuyển bàn
		private void btnChuyenBan_Click(object sender, EventArgs e)
		{
			if (cbbOldTable.SelectedItem is KeyValuePair<string, string> oldTableItem &&
				cbbNewTable.SelectedItem is KeyValuePair<string, string> newTableItem)
			{
				string maBanCu = oldTableItem.Key;
				string maBanMoi = newTableItem.Key;

				// Xác nhận từ người dùng
				DialogResult result = MessageBox.Show(
					$"Bạn có thật sự muốn chuyển từ bàn {oldTableItem.Value} sang bàn {newTableItem.Value} không?",
					"Chuyển bàn",
					MessageBoxButtons.OKCancel,
					MessageBoxIcon.Question);

				if (result == DialogResult.OK)
				{
					// Gọi hàm chuyển bàn
					ChuyenBan(maBanCu, maBanMoi);
					loadDanhSachOrderLenListView(maBanMoi);
					loaddulieuorder(maBanMoi,MaHoaDonToEdit);
					loaddulieubanlenkhung();
				}
			}
			else
			{
				MessageBox.Show("Dữ liệu bàn không hợp lệ. Vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion



		#region Load tên bàn ra ô cbb để gộp bàn
		void LoadGopBan1()
		{
			try
			{
				string Lenh = @"SELECT MABAN, TENBAN FROM BAN WHERE TRANGTHAI = N'Đã đặt' ";
				//string Lenh = @"b.MABAN, b.TENBAN FROM BAN b,HOADON h WHERE b.MABAN=h.MABAN and b.TRANGTHAI = N'Đã đặt'";
				using (SqlConnection conn = new SqlConnection(chuoiketnoi))
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand(Lenh, conn);
					SqlDataReader reader = cmd.ExecuteReader();
					cbbGopBan1.Items.Clear();

					while (reader.Read())
					{
						// Thêm tên bàn vào ComboBox với giá trị MABAN
						cbbGopBan1.Items.Add(new KeyValuePair<string, string>(reader.GetString(0), reader.GetString(1)));
					}

					conn.Close();
				}

				// Thiết lập DisplayMember và ValueMember cho ComboBox
				cbbGopBan1.DisplayMember = "Value";
				cbbGopBan1.ValueMember = "Key";

			}
			catch
			{
				return;
			}
			
		}

		void LoadGopBan2()
		{
			try
			{
				string Lenh = @"SELECT MABAN, TENBAN FROM BAN WHERE TRANGTHAI = N'Đã đặt' ";
				//string Lenh = @"b.MABAN, b.TENBAN FROM BAN b,HOADON h WHERE b.MABAN=h.MABAN and b.TRANGTHAI = N'Đã đặt'";
				using (SqlConnection conn = new SqlConnection(chuoiketnoi))
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand(Lenh, conn);
					SqlDataReader reader = cmd.ExecuteReader();
					cbbGopBan2.Items.Clear();

					while (reader.Read())
					{
						// Thêm tên bàn vào ComboBox với giá trị MABAN
						cbbGopBan2.Items.Add(new KeyValuePair<string, string>(reader.GetString(0), reader.GetString(1)));
					}

					conn.Close();
				}

				// Thiết lập DisplayMember và ValueMember cho ComboBox
				cbbGopBan2.DisplayMember = "Value";
				cbbGopBan2.ValueMember = "Key";
			}
			catch {  return; }
			
		}

		#endregion

		#region Gộp bàn
		private void btnGopBan_Click(object sender, EventArgs e)
		{
			if (cbbGopBan1.SelectedItem == null || cbbGopBan2.SelectedItem == null)
			{
				MessageBox.Show("Vui lòng chọn bàn thứ nhất và bàn thứ hai để gộp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			string firstTableId = ((KeyValuePair<string, string>)cbbGopBan1.SelectedItem).Key;
			string secondTableId = ((KeyValuePair<string, string>)cbbGopBan2.SelectedItem).Key;

			DialogResult result = MessageBox.Show($"Bạn có muốn gộp bàn {cbbGopBan1.Text} vào bàn {cbbGopBan2.Text} không?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			if (result != DialogResult.OK) return;

		
			try
			{
				using (SqlConnection conn = new SqlConnection(chuoiketnoi))
				{
					conn.Open();

					// Tạo transaction để đảm bảo tính toàn vẹn dữ liệu
					using (SqlTransaction transaction = conn.BeginTransaction())
					{
						try
						{
							// Cập nhật mã bàn trong bảng ORDER_MON
							string updateOrderMon = @"
						UPDATE ORDER_MON
						SET MABAN = @SecondMABan
						WHERE MABAN = @FirstMABan";
							using (SqlCommand cmd = new SqlCommand(updateOrderMon, conn, transaction))
							{
								cmd.Parameters.AddWithValue("@FirstMABan", firstTableId);
								cmd.Parameters.AddWithValue("@SecondMABan", secondTableId);
								cmd.ExecuteNonQuery();
							}

							// Xử lý món ăn từ bàn thứ nhất sang bàn thứ hai trong bảng HOADON
							string mergeQuery = @"
                    DECLARE @SecondHD CHAR(50) = (SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @SecondMABan AND TRANGTHAI = N'Chưa thanh toán');
                    DECLARE @FirstHD CHAR(50) = (SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @FirstMABan AND TRANGTHAI = N'Chưa thanh toán');

                    -- Chuyển các món trùng lặp
                    UPDATE ct2
                    SET ct2.SOLUONG = ct2.SOLUONG + ct1.SOLUONG
                    FROM ORDER_MON ct1
                    INNER JOIN ORDER_MON ct2
                    ON ct1.MASP = ct2.MASP AND ct2.MAHD = @SecondHD
                    WHERE ct1.MAHD = @FirstHD;

                    -- Chuyển các món không trùng lặp
                    UPDATE ct1
                    SET MAHD = @SecondHD
                    FROM ORDER_MON ct1
                    LEFT JOIN ORDER_MON ct2
                    ON ct1.MASP = ct2.MASP AND ct2.MAHD = @SecondHD
                    WHERE ct1.MAHD = @FirstHD AND ct2.MASP IS NULL;

					-- Cập nhật tổng tiền của hóa đơn bàn thứ hai
                    UPDATE HOADON
                    SET TONGTIEN = 
                        (SELECT ISNULL(SUM(om.SOLUONG * sp.GIA), 0)
                         FROM ORDER_MON om
                         JOIN SANPHAM sp ON om.MASP = sp.MASP
                         WHERE om.MAHD = @SecondHD)
                    WHERE MAHD = @SecondHD;

                    -- Xóa hóa đơn của bàn thứ nhất
                    DELETE FROM ORDER_MON  WHERE MAHD = @FirstHD;;
					-- Xóa hóa đơn của bàn thứ nhất
                    DELETE FROM HOADON WHERE MAHD = @FirstHD;";

							using (SqlCommand cmd = new SqlCommand(mergeQuery, conn, transaction))
							{
								cmd.Parameters.AddWithValue("@FirstMABan", firstTableId);
								cmd.Parameters.AddWithValue("@SecondMABan", secondTableId);
								cmd.ExecuteNonQuery();
							}

							// Cập nhật trạng thái bàn
							string updateBan = @"
                    UPDATE BAN
                    SET TRANGTHAI = CASE
                        WHEN MABAN = @FirstMABan THEN N'Trống'
                        WHEN MABAN = @SecondMABan THEN N'Đã đặt'
                    END
                    WHERE MABAN IN (@FirstMABan, @SecondMABan)";
							using (SqlCommand cmd = new SqlCommand(updateBan, conn, transaction))
							{
								cmd.Parameters.AddWithValue("@FirstMABan", firstTableId);
								cmd.Parameters.AddWithValue("@SecondMABan", secondTableId);
								cmd.ExecuteNonQuery();
							}

							// Cập nhật tổng tiền hóa đơn của bàn thứ hai
						/*	string updateTongTienQuery = @"
						DECLARE @SecondHD CHAR(50) = (SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @SecondMABan AND TRANGTHAI = N'Chưa thanh toán');
						DECLARE @FirstHD CHAR(50) = (SELECT TOP 1 MAHD FROM HOADON WHERE MABAN = @FirstMABan AND TRANGTHAI = N'Chưa thanh toán');

	
                        UPDATE HOADON
                        SET TONGTIEN = TONGTIEN + 
                            (SELECT ISNULL(SUM(SOLUONG * sp.GIA), 0)
                             FROM ORDER_MON om
                             JOIN SANPHAM sp ON om.MASP = sp.MASP
                             WHERE MAHD = @FirstHD)
                        WHERE MAHD = @SecondHD;";

							using (SqlCommand cmd = new SqlCommand(updateTongTienQuery, conn, transaction))
							{
								cmd.Parameters.AddWithValue("@FirstMABan", firstTableId);
								cmd.Parameters.AddWithValue("@SecondMABan", secondTableId);
								cmd.ExecuteNonQuery();
							}*/

							// Cam kết transaction
							transaction.Commit();

							// Cập nhật giao diện
							loadDanhSachOrderLenListView(secondTableId);
							loaddulieuorder(secondTableId, MaHoaDonToEdit);
							loaddulieubanlenkhung();

							MessageBox.Show("Gộp bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						catch (Exception ex)
						{
							transaction.Rollback();
							MessageBox.Show($"Lỗi khi gộp bàn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		
		#endregion

		//------------------------------------------------------------------------------

	}
}
