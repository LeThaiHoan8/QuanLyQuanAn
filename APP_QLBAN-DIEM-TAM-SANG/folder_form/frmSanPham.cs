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
//Thư viện excel

using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Globalization;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmSanPham : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();
		public frmSanPham()
		{
			InitializeComponent();
		}

		private void frmSanPham_Load(object sender, EventArgs e)
		{
			txtMaSP.Text = TangMa();
			txtMaSP.Enabled = false;
			ketnoicsdl();
			loaddulieulenluoi();
			dinhdangluoi();

			loadcombobox1(cmbMaDM);
			loadcombobox2(cmbMaKM);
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

			String sql = "SELECT *FROM SANPHAM";

			SqlDataAdapter da = new SqlDataAdapter(sql, con);//SqlDataAdapter: lấy dữ liệu từ csdl
			DataTable dt = new DataTable();//DataTable:lưu trữ hoặc quản lý dữ liệu // khai báo báo datatable
			da.Fill(dt);//lấy(đổ) dữ liệu từ csdl qua dataset hoặc datatable
			dataGridView1.DataSource = dt;//từ dữ liệu của datatable gán qua bảng gridview

		}
		//------------------------------------------------------------------------------	
		
		//---------------------------------------LOAD COMBOBOX---------------------------------------
		//hàm load combobox lên vùng nhập liệu
		private void loadcombobox1(ComboBox cmb)
		{
			try
			{
				//khi để chung 2 combobox trong 1 lệnh sql mà 2 lớp này có quan hệ với nhau thì sẽ bị trùng dữ liệu
				//String sql = "SELECT  *FROM LOP,GIAOVIEN,MONHOC";//lệnh sql này không ràng buộc dữ liệu 
				String sql = "SELECT * FROM DANHMUC";
				//String sql = "SELECT DISTINCT * FROM LOP l, GIAOVIEN gv,MONHOC mh where l.MaGiaoVien = gv.MaGV and l.MaMonHoc = mh.MaMonHoc";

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
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng danh mục");
			}

		}

		//hàm load combobox lên vùng nhập liệu
		private void loadcombobox2(ComboBox cmb)
		{
			try
			{
				//khi để chung 2 combobox trong 1 lệnh sql mà 2 lớp này có quan hệ với nhau thì sẽ bị trùng dữ liệu
				//String sql = "SELECT  *FROM LOP,GIAOVIEN,MONHOC";//lệnh sql này không ràng buộc dữ liệu 
				String sql = "SELECT * FROM KHUYENMAI";
				//String sql = "SELECT DISTINCT * FROM LOP l, GIAOVIEN gv,MONHOC mh where l.MaGiaoVien = gv.MaGV and l.MaMonHoc = mh.MaMonHoc";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cmb.DataSource = dt;
				cmb.DisplayMember = dt.Columns["TENKM"].ToString();
				cmb.ValueMember = dt.Columns["MAKM"].ToString();
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bảng khuyến mãi");
			}

		}
		//------------------------------------------------------------------------------

		//---------------------------------------HÀM KHAI BÁO---------------------------------------
		//hàm định dạng lưới 
		private void dinhdangluoi()
		{
			dataGridView1.Columns[0].HeaderText = "Mã sản phẩm";
			dataGridView1.Columns[0].Width = 80;
			dataGridView1.Columns[1].HeaderText = "Tên sản phẩm";
			dataGridView1.Columns[1].Width = 130;
			dataGridView1.Columns[2].HeaderText = "Gía";
			dataGridView1.Columns[2].Width = 80;
			dataGridView1.Columns[3].HeaderText = "Mô tả";
			dataGridView1.Columns[3].Width = 130;
			
			dataGridView1.Columns[4].HeaderText = "Hình ảnh";
			dataGridView1.Columns[4].Width = 80;
			dataGridView1.Columns[5].HeaderText = "Mã danh mục";
			dataGridView1.Columns[5].Width = 80;
			dataGridView1.Columns[6].HeaderText = "Mã khuyến mãi";
			dataGridView1.Columns[6].Width = 80;
		}

		//hàm lấy dữ liệu của ảnh
		private string GetFieldValues(string sql)
		{
			string result = string.Empty; // Khởi tạo biến kết quả
			using (SqlCommand cmd = new SqlCommand(sql, con))
			{
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					if (reader.Read()) // Đọc kết quả
					{
						// Kiểm tra nếu có giá trị ở cột đầu tiên
						if (!reader.IsDBNull(0))
						{
							result = reader.GetString(0); // Lấy giá trị string
						}
					}
				}
			}
			return result; // Trả về đường dẫn ảnh
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				if (e.RowIndex == -1) return; // Bỏ qua hàng tiêu đề
				if (dataGridView1.Rows[e.RowIndex].Cells[0].Value == null ||
					string.IsNullOrEmpty(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString()))
				{
					txtMaSP.Text = TangMa();
					txtTenSP.Text = "";
					return;
				}

				if (e.RowIndex >= 0)
				{
					// Cập nhật thông tin sản phẩm
					txtMaSP.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
					txtTenSP.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
					txtGia.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
					txtMota.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
					
					txtAnh.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
					cmbMaDM.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
					cmbMaKM.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();

					// Lấy đường dẫn ảnh từ cơ sở dữ liệu
					string sqlGetImage = "SELECT HINHANH FROM SANPHAM WHERE MASP=N'" + txtMaSP.Text + "'";
					txtAnh.Text = GetFieldValues(sqlGetImage);

					// Kiểm tra đường dẫn ảnh và cập nhật hình ảnh trong PictureBox
					if (!string.IsNullOrEmpty(txtAnh.Text) && System.IO.File.Exists(txtAnh.Text))
					{
						picAnh.Image = Image.FromFile(txtAnh.Text);
						picAnh.SizeMode = PictureBoxSizeMode.StretchImage;
					}
					else
					{
						picAnh.Image = null; // Xóa ảnh nếu đường dẫn không hợp lệ
					}
				}
			}
			catch
			{
				MessageBox.Show("Không load được dữ liệu");
			}
		}

		private string TangMa()
		{
			
			string sql = "SELECT TOP 1 MASP FROM SANPHAM " +
						 "WHERE MASP LIKE 'SP%' " +
						 "ORDER BY MASP DESC";

			// Tạo kết nối với cơ sở dữ liệu
			using (SqlConnection con = new SqlConnection(chuoiketnoi))
			{
				SqlCommand cmd = new SqlCommand(sql, con);
				con.Open();
				object result = cmd.ExecuteScalar();

				if (result != null)
				{
					string maxMaLop = result.ToString();

				
					if (maxMaLop.StartsWith("SP") && int.TryParse(maxMaLop.Substring(2), out int maxNumber))
					{
						
						maxNumber += 1;
						return "SP" + maxNumber.ToString("D3");
					}
					else
					{
						
						return "SP001";
					}
				}
				else
				{
					
					return "SP001";
				}
			}
		}

		//------------------------------------------------------------------------------
		private void btnMo_Click(object sender, EventArgs e)
		{

			OpenFileDialog dlgOpen = new OpenFileDialog();
			// Cập nhật bộ lọc để bao gồm định dạng PNG
			dlgOpen.Filter = "Bitmap(*.bmp)|*.bmp|JPEG(*.jpg)|*.jpg|GIF(*.gif)|*.gif|PNG(*.png)|*.png|All files(*.*)|*.*";
			dlgOpen.FilterIndex = 5; // Đặt chỉ số bộ lọc cho định dạng PNG chọn số nào thì thư mục mở lên chỉ hiện đuôi file tới đó
			/*	Bitmap: Chỉ số 1
				JPEG: Chỉ số 2
				GIF: Chỉ số 3
				PNG: Chỉ số 4
				All files: Chỉ số 5*/
			dlgOpen.Title = "Chọn ảnh minh hoạ cho sản phẩm";

			if (dlgOpen.ShowDialog() == DialogResult.OK)
			{
				picAnh.Image = Image.FromFile(dlgOpen.FileName);
				picAnh.SizeMode=PictureBoxSizeMode.StretchImage;
				txtAnh.Text = dlgOpen.FileName; // Lưu đường dẫn file vào textbox
			}
		}

		private void picAnh_Click(object sender, EventArgs e)
		{
			Form zoomForm = new Form();
			PictureBox zoomedPictureBox = new PictureBox();

			zoomedPictureBox.Image = picAnh.Image; // Sao chép hình ảnh từ PictureBox ban đầu
			zoomedPictureBox.SizeMode = PictureBoxSizeMode.Zoom; // Đặt chế độ hiển thị
			zoomForm.ClientSize = zoomedPictureBox.Image.Size;// Đặt kích thước của Form dựa trên kích thước của hình ảnh
			zoomedPictureBox.Dock = DockStyle.Fill; // Để hình ảnh chiếm toàn bộ form

			zoomForm.Controls.Add(zoomedPictureBox);// Thêm PictureBox vào Form
													//zoomForm.WindowState = FormWindowState.Maximized; // Đặt form ở chế độ toàn màn hình
			zoomForm.ShowDialog(); // Hiển thị form

		}

		//---------------------------------------5 NÚT CƠ BẢN---------------------------------------
		//dùng Parameters
		/*	private void btnThem_Click(object sender, EventArgs e)
			{
				string Ma = TangMa();
				string Ten = txtTenSP.Text.Trim();
				string Gia = txtGia.Text;
				string Mota = txtMota.Text.Trim();
				string Hinh = txtAnh.Text.Trim(); // Lấy đường dẫn ảnh từ textbox
				string MaDM = cmbMaDM.SelectedValue.ToString().Trim(); // Lấy giá trị của combobox
				string MaKM = cmbMaKM.SelectedValue.ToString().Trim();

				errorProvider1.Clear();

				// Kiểm tra tính hợp lệ của các trường dữ liệu
				if (txtMaSP.Text == "")
				{
					errorProvider1.SetError(txtMaSP, "Mã sản phẩm không được trống");
					MessageBox.Show("Mã sản phẩm không được trống", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtMaSP.Focus();
					return;
				}
				if (txtTenSP.Text == "")
				{
					errorProvider1.SetError(txtTenSP, "Tên sản phẩm không được trống");
					MessageBox.Show("Tên sản phẩm không được trống", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtTenSP.Focus();
					return;
				}

				if (!decimal.TryParse(Gia, out decimal GiaSP) || GiaSP <= 0)
				{
					errorProvider1.SetError(txtGia, "Giá sản phẩm phải là số dương");
					MessageBox.Show("Giá sản phẩm phải là số dương", "Thông báo",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
					txtGia.Focus();
					return;
				}

				try
				{
					// Lấy giá trị giảm giá từ bảng KHUYENMAI
					decimal GiamGia = 1.0m; // Mặc định không giảm giá
					string sqlLayGiamGia = "SELECT GIAMGIA FROM KHUYENMAI WHERE MAKM = @MaKM";
					using (SqlCommand cmd = new SqlCommand(sqlLayGiamGia, con))
					{
						cmd.Parameters.AddWithValue("@MaKM", MaKM);
						object result = cmd.ExecuteScalar();
						if (result != null && decimal.TryParse(result.ToString(), out decimal discount))
						{
							GiamGia = 1 - discount; // Tính giá sau giảm giá
						}
					}

					// Tính giá sau giảm giá
					decimal GiaSauKhuyenMai = GiaSP * GiamGia;

					// Thêm sản phẩm vào cơ sở dữ liệu
					string sqlThem = "INSERT INTO SANPHAM (MASP, TENMON, GIA, MOTA, HINHANH, MADANHMUC, MAKM) " +
									 "VALUES (@Ma, @Ten, @Gia, @Mota, @Hinh, @MaDM, @MaKM)";
					using (SqlCommand command = new SqlCommand(sqlThem, con))
					{
						command.Parameters.AddWithValue("@Ma", Ma);
						command.Parameters.AddWithValue("@Ten", Ten);
						command.Parameters.AddWithValue("@Gia", GiaSauKhuyenMai); // Lưu giá sau khuyến mãi
						command.Parameters.AddWithValue("@Mota", Mota);
						command.Parameters.AddWithValue("@Hinh", Hinh);
						command.Parameters.AddWithValue("@MaDM", MaDM);
						command.Parameters.AddWithValue("@MaKM", MaKM);
						command.ExecuteNonQuery(); // Thực thi câu lệnh SQL
					}

					MessageBox.Show("Thêm thành công");
					loaddulieulenluoi();

					// Tạo mã sản phẩm mới
					txtMaSP.Text = TangMa();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Thêm thất bại. Lỗi: " + ex.Message);
				}
			}
	*/

		//dùng ghép chuỗi
		private void btnThem_Click(object sender, EventArgs e)
		{
			string Ma = TangMa();
			string Ten = txtTenSP.Text.Trim();
			string Gia = txtGia.Text;
			string Mota = txtMota.Text.Trim();
			string Hinh = txtAnh.Text.Trim(); // Lấy đường dẫn ảnh từ textbox
			string MaDM = cmbMaDM.SelectedValue.ToString().Trim(); // Lấy giá trị của combobox
			string MaKM = cmbMaKM.SelectedValue.ToString().Trim();

			errorProvider1.Clear();

			// Kiểm tra tính hợp lệ của các trường dữ liệu
			if (txtMaSP.Text == "")
			{
				errorProvider1.SetError(txtMaSP, "Mã sản phẩm không được trống");
				MessageBox.Show("Mã sản phẩm không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaSP.Focus();
				return;
			}

			errorProvider1.Clear();
			if (txtTenSP.Text == "")
			{
				errorProvider1.SetError(txtTenSP, "Tên sản phẩm không được trống");
				MessageBox.Show("Tên sản phẩm không được trống", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenSP.Focus();
				return;
			}

			errorProvider1.Clear();
			if (!decimal.TryParse(Gia, out decimal GiaSP) || GiaSP <= 0)
			{
				errorProvider1.SetError(txtGia, "Giá sản phẩm phải là số dương");
				MessageBox.Show("Giá sản phẩm phải là số dương", "Thông báo",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGia.Focus();
				return;
			}

			try
			{
				// Lấy giá trị giảm giá từ bảng KHUYENMAI
				decimal GiamGia = 1.0m; // Mặc định không giảm giá

				string sqlLayGiamGia = $"SELECT GIAMGIA FROM KHUYENMAI WHERE MAKM = '{MaKM}'";
				SqlCommand cmd = new SqlCommand(sqlLayGiamGia, con);
				object result = cmd.ExecuteScalar();

				if (result != null && decimal.TryParse(result.ToString(), out decimal discount))
				{
					GiamGia = 1 - discount; // Tính giá sau giảm giá
				}

				// Tính giá sau giảm giá
				decimal GiaSauKhuyenMai = GiaSP * GiamGia;

				// Ghép chuỗi để tạo câu lệnh SQL
				string sqlThem = $"INSERT INTO SANPHAM (MASP, TENMON, GIA, MOTA, HINHANH, MADANHMUC, MAKM) " +
								 $"VALUES ('{Ma}', N'{Ten}', {GiaSauKhuyenMai}, N'{Mota}', N'{Hinh}', '{MaDM}', '{MaKM}')";

				SqlCommand command = new SqlCommand(sqlThem, con);
				command.ExecuteNonQuery(); // Thực thi câu lệnh SQL

				MessageBox.Show("Thêm thành công");
				loaddulieulenluoi();

				// Tạo mã sản phẩm mới
				txtMaSP.Text = TangMa();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Thêm thất bại. Lỗi: " + ex.Message);
			}
		}
	
		private void btnSua_Click(object sender, EventArgs e)
		{
			// Lấy dữ liệu từ giao diện
			string Ma = txtMaSP.Text.Trim().Replace("'", "''"); // Escape ký tự đặc biệt
			string Ten = txtTenSP.Text.Trim().Replace("'", "''");
			string Gia = txtGia.Text.Trim();
			string Mota = txtMota.Text.Trim().Replace("'", "''");
			string Hinh = txtAnh.Text.Trim().Replace("'", "''");
			string MaDM = cmbMaDM.SelectedValue.ToString().Trim().Replace("'", "''");
			string MaKM = cmbMaKM.SelectedValue.ToString().Trim().Replace("'", "''");

			errorProvider1.Clear();

			// Kiểm tra tính hợp lệ của dữ liệu
			if (string.IsNullOrWhiteSpace(Ma))
			{
				errorProvider1.SetError(txtMaSP, "Mã sản phẩm không được trống");
				MessageBox.Show("Mã sản phẩm không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaSP.Focus();
				return;
			}

			errorProvider1.Clear();
			if (string.IsNullOrWhiteSpace(Ten))
			{
				errorProvider1.SetError(txtTenSP, "Tên sản phẩm không được trống");
				MessageBox.Show("Tên sản phẩm không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenSP.Focus();
				return;
			}

			errorProvider1.Clear();
			if (!decimal.TryParse(Gia, out decimal GiaSP) || GiaSP <= 0)
			{
				errorProvider1.SetError(txtGia, "Giá sản phẩm phải là số dương");
				MessageBox.Show("Giá sản phẩm phải là số dương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtGia.Focus();
				return;
			}

			try
			{
				// Lấy giá trị giảm giá từ bảng KHUYENMAI
				decimal GiamGia = 1.0m; // Mặc định không giảm giá
				string sqlLayGiamGia = $"SELECT GIAMGIA FROM KHUYENMAI WHERE MAKM = '{MaKM}'";
				SqlCommand cmd = new SqlCommand(sqlLayGiamGia, con);
				object result = cmd.ExecuteScalar();
				if (result != null && decimal.TryParse(result.ToString(), out decimal discount))
				{
					GiamGia = 1 - discount; // Tính giá sau giảm giá
				}

				// Tính giá sau giảm giá
				decimal GiaSauKhuyenMai = GiaSP * GiamGia;

				// Lệnh SQL cập nhật dữ liệu
				string sqlSua = $"UPDATE SANPHAM SET " +
								$"TENMON = N'{Ten}', " +
								$"GIA = {GiaSauKhuyenMai}, " +
								$"MOTA = N'{Mota}', " +
								$"HINHANH = N'{Hinh}', " +
								$"MADANHMUC = '{MaDM}', " +
								$"MAKM = '{MaKM}' " +
								$"WHERE MASP = '{Ma}'";

				// Thực thi câu lệnh SQL
				SqlCommand command = new SqlCommand(sqlSua, con);
				command.ExecuteNonQuery();

				MessageBox.Show("Sửa thành công");
				loaddulieulenluoi();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Sửa thất bại: " + ex.Message);
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			// Lấy mã sản phẩm cần xóa từ textbox
			string Ma = txtMaSP.Text.Trim();

			// Lệnh SQL để xóa sản phẩm
			string sqlxoa = "DELETE FROM SANPHAM WHERE MASP = '" + Ma + "'";

			if (dataGridView1.Rows.Count == 0)
			{
				return;
			}
			DialogResult dr = MessageBox.Show(" Có chắc chắn xóa sản phẩm này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
			Close();
		}

		private void btnTimkiem_Click(object sender, EventArgs e)
		{
			try
			{
				string ten = txtTimten.Text.Trim();

				String sql = "SELECT *FROM SANPHAM" +
							" WHERE TENMON like N'%" + ten + "%'";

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

				String sql = "SELECT *FROM SANPHAM" +
							" WHERE TENMON like N'%" + ten + "%'";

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
			

			InSP inSP = new InSP();
			inSP.ShowDialog();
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
							string MaSP = TangMa(); // Hàm tự động tạo mã sản phẩm.
							string TenMon = row[1].ToString();
							//float Gia = float.Parse(row[2].ToString());
							string Gia = row[2]?.ToString().Trim();
							string MoTa = row[3].ToString();
							string HinhAnh = row[4].ToString();
							string MaDanhMuc = row[5].ToString();
							string MaKM = row[6].ToString();

							int GiaBan = 0;
							if (!string.IsNullOrEmpty(Gia) && int.TryParse(Gia, out int temp))
							{
								GiaBan = temp;
							}
							// Chỉ thêm nếu dữ liệu cần thiết tồn tại
							if (!string.IsNullOrEmpty(MaSP) && !string.IsNullOrEmpty(TenMon))
							{


								string sqlInsert = "INSERT INTO SANPHAM(MASP, TENMON, GIA, MOTA, HINHANH, MADANHMUC, MAKM) " +
											   "VALUES ('" + MaSP + "', N'" + TenMon + "', '" + GiaBan + "', N'" + MoTa + "', N'" + HinhAnh + "', '" + MaDanhMuc + "', '" + MaKM + "')";


								SqlCommand command = new SqlCommand(sqlInsert, conn);
								command.ExecuteNonQuery();

								loaddulieulenluoi();

								txtMaSP.Text = TangMa();
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show($"Thêm sản phẩm thất bại: {ex.Message}");
						}
					}
				}
			}
		}


		//------------------------------------------------------------------------------
		private void btnSua_Click1(object sender, EventArgs e)
		{
			// Lấy mã sản phẩm cần sửa từ textbox
			string Ma = txtMaSP.Text.Trim();
			string Ten = txtTenSP.Text.Trim();
			string Gia = txtGia.Text;
			string Mota = txtMota.Text.Trim();

			string Hinh = txtAnh.Text.Trim(); // Lưu đường dẫn ảnh
			string MaDM = cmbMaDM.SelectedValue.ToString().Trim(); // lấy giá trị của combobox
			string MaKM = cmbMaKM.SelectedValue.ToString().Trim();

			// Lệnh SQL để sửa dữ liệu
			string sqlsua = "UPDATE SANPHAM SET " +
							"TENMON = N'" + Ten + "', " +
							"GIA = '" + Gia + "', " +
							"MOTA = N'" + Mota + "', " +

							"HINHANH = N'" + Hinh + "', " +
							"MADANHMUC = '" + MaDM + "', " +
							"MAKM = '" + MaKM + "' " +
							"WHERE MASP = '" + Ma + "'";

			errorProvider1.Clear();

			if (string.IsNullOrWhiteSpace(Ma))
			{
				errorProvider1.SetError(txtMaSP, "Mã sản phẩm không được trống");
				MessageBox.Show("Mã sản phẩm không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMaSP.Focus();
				return;
			}

			errorProvider1.Clear();
			if (string.IsNullOrWhiteSpace(Ten))
			{
				errorProvider1.SetError(txtTenSP, "Tên sản phẩm không được trống");
				MessageBox.Show("Tên sản phẩm không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtTenSP.Focus();
				return;
			}

			errorProvider1.Clear();
			int GiaSP;
			if (!string.IsNullOrWhiteSpace(Gia) && !int.TryParse(Gia, out GiaSP))
			{
				errorProvider1.SetError(txtGia, "Sai định dạng giá");
				return;
			}

			try
			{
				SqlCommand command = new SqlCommand(sqlsua, con);
				command.ExecuteNonQuery(); // Thực thi câu lệnh SQL
				MessageBox.Show("Sửa thành công");
				loaddulieulenluoi();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Sửa thất bại: " + ex.Message);
			}
		}

	}
}
