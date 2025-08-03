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
using Excel = Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Globalization;
using System.Net.NetworkInformation;
using APP_QLBAN_DIEM_TAM_SANG.folder_in_an_report_;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_form
{
	public partial class frmHoaDon : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();

		public string TenNhanVien { get; set; }
		public string TrangThai { get; set; }
		public DateTime? NgayTu { get; set; }
		public DateTime? NgayDen { get; set; }
		public double? TongTienTu { get; set; }
		public double? TongTienDen { get; set; }

		public frmHoaDon(string TenNhanVien, string TrangThai, DateTime NgayTu, DateTime NgayDen, double TongTienTu, double TongTienDen)
		{
			this.TenNhanVien = TenNhanVien;
			this.TrangThai = TrangThai;
			this.NgayTu = NgayTu;
			this.NgayDen = NgayDen;
			this.TongTienTu = TongTienTu;
			this.TongTienDen = TongTienDen;
		}

		public frmHoaDon()
		{
			InitializeComponent();
		}
		private void frmHoaDon_Load(object sender, EventArgs e)
		{
			/*txtMaHD.Enabled = false;*/
			anControll();
			ketnoicsdl();
			loaddulieulenluoi();
			dinhdangluoi();

			loadcombobox1(cmbNhanVien);
			loadcombobox2(cmbBan);

			loadcombobox3(cmbTimTen);
			
		}

		private void anControll()
		{
			txtMaHD.Enabled = false;
			cmbNhanVien.Enabled = false;
			dtpNgay.Enabled = false;
			txtTongtien.Enabled = false;
			cmbBan.Enabled = false;
			txtTrangthai.Enabled = false;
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
		{

			string sql = "select hd.MAHD,nv.TENNV,hd.NGAY,hd.TONGTIEN,b.TENBAN,hd.TRANGTHAI from HOADON hd, nhanvien nv, ban b " +
				" where hd.MANV=nv.MANV and hd.MABAN=b.MABAN ";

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
				


				return;
			}

			//Nếu e.RowIndex nằm trong phạm vi hợp lệ, tiếp tục các bước kiểm tra và lấy dữ liệu.
			if (e.RowIndex >= 0) //lệnh này tránh người dùng click sai làm chạy vào code
			{

				txtMaHD.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
				//giải thích c2: lấy dữ liệu từ lưới từ hàng ngang ở hàng con trỏ chuột nhấp vào và ô của thứ 0

				cmbNhanVien.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
				
				dtpNgay.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
				txtTongtien.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
				cmbBan.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
				txtTrangthai.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
			
			}
		}


	


		//hàm định dạng lưới 
		private void dinhdangluoi()
		{
			dataGridView1.Columns[0].HeaderText = "Mã Hóa Đơn";
			dataGridView1.Columns[0].Width = 110;

			dataGridView1.Columns[1].HeaderText = "Tên Nhân Viên";
			dataGridView1.Columns[1].Width = 130;

			dataGridView1.Columns[2].HeaderText = "Ngày lập";
			dataGridView1.Columns[2].Width = 130;

			dataGridView1.Columns[3].HeaderText = "Tổng tiền";
			dataGridView1.Columns[3].Width = 130;

			dataGridView1.Columns[4].HeaderText = "Bàn";
			dataGridView1.Columns[4].Width = 130;

			dataGridView1.Columns[5].HeaderText = "Trạng Thái";
			dataGridView1.Columns[5].Width = 130;

		

	



		}

		//hàm load combobox lên vùng nhập liệu
		private void loadcombobox2(ComboBox cmb)
		{
			try
			{
				 
				String sql = "SELECT * FROM BAN";
				
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cmb.DataSource = dt;
				cmb.DisplayMember = dt.Columns["TENBAN"].ToString();
				cmb.ValueMember = dt.Columns["MABAN"].ToString();
			}
			catch
			{
				MessageBox.Show("Không load được combobox của bàn");
			}

		}

		private void loadcombobox1(ComboBox cmb)
		{
			try
			{ 
				String sql = "SELECT * FROM NHANVIEN";
				//String sql = "SELECT DISTINCT * FROM LOP l, GIAOVIEN gv,MONHOC mh where l.MaGiaoVien = gv.MaGV and l.MaMonHoc = mh.MaMonHoc";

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

		private void loadcombobox3(ComboBox cmb)
		{
			try
			{
				// Câu lệnh SQL để lấy tất cả nhân viên từ bảng NHANVIEN
				string sql = "SELECT MANV, TENNV FROM NHANVIEN"; // Chỉ lấy các cột cần thiết để giảm thiểu dữ liệu không cần thiết

				// Sử dụng SqlDataAdapter để lấy dữ liệu từ cơ sở dữ liệu
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt); // Đổ dữ liệu vào DataTable

				// Kiểm tra xem có dữ liệu trong DataTable không
				if (dt.Rows.Count > 0)
				{
					// Cập nhật ComboBox với DataSource từ DataTable
					cmbTimTen.DataSource = dt;
					cmbTimTen.DisplayMember = "TENNV"; // Hiển thị tên nhân viên trong ComboBox
					cmbTimTen.ValueMember = "MANV"; // Lưu giá trị là mã nhân viên

					// Nếu muốn chọn giá trị mặc định khi load (ví dụ: chọn nhân viên đầu tiên)
					//cmbTimTen.SelectedIndex = 0; // Chọn nhân viên đầu tiên mặc định
				}
				else
				{
					MessageBox.Show("Không có nhân viên nào trong cơ sở dữ liệu.");
				}
			}
			catch (Exception ex)
			{
				// Xử lý ngoại lệ và hiển thị thông báo lỗi
				MessageBox.Show("Lỗi khi tải dữ liệu nhân viên: " + ex.Message);
			}

		}


		//------------------------------------------------------------------------------
		private void btnXoa_Click(object sender, EventArgs e)
		{
			string Ma = txtMaHD.Text.Trim();

			string sqlxoa = "DELETE HOADON WHERE MAHD='" + Ma + "'";
			if (dataGridView1.Rows.Count == 0)
			{
				return;
			}
			DialogResult dr = MessageBox.Show(" Có chắc chắn xóa hóa đơn này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

		private void btnIn_Click(object sender, EventArgs e)
		{
			/*InDanhSachHoaDon frm=new InDanhSachHoaDon();
			frm.ShowDialog();*/

			InDanhSachHoaDon formInHoaDon = new InDanhSachHoaDon
			{
				TenNhanVien = cmbTimTen.Text.Trim(),
				TrangThai = cmbTimTrangThai.SelectedItem?.ToString(),
				NgayTu = dtpNgayBD.Value,
				NgayDen = dtpNgayKT.Value,
				TongTienTu = double.TryParse(numudTienTu.Text, out var tongTienTu) ? tongTienTu : (double?)null,
				TongTienDen = double.TryParse(numudTienDen.Text, out var tongTienDen) ? tongTienDen : (double?)null
			};

			formInHoaDon.ShowDialog();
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
		//---------------------------------------TÌM KIẾM NÂNG CAO---------------------------------------
		//điều khiển phần tìm kiểm của Form
		private void chkTimTen_CheckedChanged(object sender, EventArgs e)
		{
			//đoạn nàu dùng để ẩn hiện các nút 
			if (chkTimTen.Checked == true)
			{
				chkTimTrangThai.Visible = false; cmbTimTrangThai.Visible = false;

				pnTimNgay.Visible = false;
				pnTimTongTien.Visible = false;
			}
			else
			{
				chkTimTrangThai.Visible = true; cmbTimTrangThai.Visible = true;

				pnTimNgay.Visible = true;
				pnTimTongTien.Visible = true;
			}
		}

		private void chkTimTrangThai_CheckedChanged(object sender, EventArgs e)
		{
			//đoạn nàu dùng để ẩn hiện các nút 
			if (chkTimTrangThai.Checked == true)
			{
				chkTimTen.Visible = false; cmbTimTen.Visible=false;

				pnTimNgay.Visible = false;
				pnTimTongTien.Visible = false;
			}
			else
			{
				chkTimTen.Visible = true;cmbTimTen.Visible=true;

				pnTimNgay.Visible = true;
				pnTimTongTien.Visible = true;
			}
		}

		private void chkTimNgay_CheckedChanged(object sender, EventArgs e)
		{
			//đoạn nàu dùng để ẩn hiện các nút 
			if (chkTimNgay.Checked == true)
			{
				chkTimTen.Visible = false; cmbTimTen.Visible=false;
				chkTimTrangThai.Visible=false; cmbTimTrangThai.Visible= false;
				
				pnTimTongTien.Visible = false;
			}
			else
			{
				chkTimTen.Visible = true; cmbTimTen.Visible = true;
				chkTimTrangThai.Visible = true; cmbTimTrangThai.Visible = true;

				pnTimTongTien.Visible = true; ;
			}
		}

		private void chkTimTongTien_CheckedChanged(object sender, EventArgs e)
		{
			//đoạn nàu dùng để ẩn hiện các nút 
			if (chkTimTongTien.Checked == true)
			{
				chkTimTen.Visible = false; cmbTimTen.Visible = false;
				chkTimTrangThai.Visible = false; cmbTimTrangThai.Visible = false;

				pnTimNgay.Visible = false;
			}
			else
			{
				chkTimTen.Visible = true; cmbTimTen.Visible = true;
				chkTimTrangThai.Visible = true; cmbTimTrangThai.Visible = true;

				pnTimNgay.Visible = true; ;
			}
		}


		private void cmbTimTen_SelectedIndexChanged(object sender, EventArgs e)
		{
			/*try
			{
				// Câu lệnh SQL để lấy tất cả nhân viên từ bảng NHANVIEN
				string sql = "SELECT MANV, TENNV FROM NHANVIEN"; // Chỉ lấy các cột cần thiết để giảm thiểu dữ liệu không cần thiết

				// Sử dụng SqlDataAdapter để lấy dữ liệu từ cơ sở dữ liệu
				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt); // Đổ dữ liệu vào DataTable

				// Kiểm tra xem có dữ liệu trong DataTable không
				if (dt.Rows.Count > 0)
				{
					// Cập nhật ComboBox với DataSource từ DataTable
					cmbTimTen.DataSource = dt;
					cmbTimTen.DisplayMember = "TENNV"; // Hiển thị tên nhân viên trong ComboBox
					cmbTimTen.ValueMember = "MANV"; // Lưu giá trị là mã nhân viên

					// Nếu muốn chọn giá trị mặc định khi load (ví dụ: chọn nhân viên đầu tiên)
					//cmbTimTen.SelectedIndex = 0; // Chọn nhân viên đầu tiên mặc định
				}
				else
				{
					MessageBox.Show("Không có nhân viên nào trong cơ sở dữ liệu.");
				}
			}
			catch (Exception ex)
			{
				// Xử lý ngoại lệ và hiển thị thông báo lỗi
				MessageBox.Show("Lỗi khi tải dữ liệu nhân viên: " + ex.Message);
			}*/
		}



		private void btnTimkiem_Click(object sender, EventArgs e)
		{
			try
			{
				// Tạo câu lệnh SQL động
				/*		string sql = "SELECT hd.MAHD, hd.NGAY, hd.TONGTIEN, hd.TRANGTHAI, kh.TENKH, nv.TENNV, b.TENBAN " +
									 "FROM HOADON hd " +
									 "LEFT JOIN KHACHHANG kh ON hd.MAKH = kh.MAKH " +
									 "LEFT JOIN NHANVIEN nv ON hd.MANV = nv.MANV " +
									 "LEFT JOIN BAN b ON hd.MABAN = b.MABAN " +
									 "WHERE 1 = 1";*/
				string sql = "SELECT hd.MAHD,nv.TENNV,hd.NGAY,hd.TONGTIEN,b.TENBAN,hd.TRANGTHAI FROM HOADON hd LEFT JOIN NHANVIEN nv ON hd.MANV = nv.MANV  LEFT JOIN BAN b ON hd.MABAN = b.MABAN WHERE 1 = 1";

				// Điều kiện tìm kiếm theo tên 
				if (chkTimTen.Checked)
				{
					string ten = cmbTimTen.Text.Trim();
					if (!string.IsNullOrEmpty(ten))
					{
						sql += " AND nv.TENNV LIKE N'%" + ten + "%'";
					}
				}

				// Điều kiện tìm kiếm theo trạng thái hóa đơn
				if (chkTimTrangThai.Checked)
				{
					string trangThai = cmbTimTrangThai.Text.Trim();
					if (!string.IsNullOrEmpty(trangThai))
					{
						sql += " AND hd.TRANGTHAI = N'" + trangThai + "'";
					}
				}

				// Điều kiện tìm kiếm theo ngày
				if (chkTimNgay.Checked)
				{
					DateTime ngayBatDau = dtpNgayBD.Value;
					DateTime ngayKetThuc = dtpNgayKT.Value;

					sql += " AND hd.NGAY BETWEEN @NgayBatDau AND @NgayKetThuc";
				}

				// Điều kiện tìm kiếm theo tổng tiền
				if (chkTimTongTien.Checked)
				{
					if (decimal.TryParse(numudTienTu.Text, out decimal tongTienTu) &&
						decimal.TryParse(numudTienDen.Text, out decimal tongTienDen))
					{
						sql += " AND hd.TONGTIEN BETWEEN @TongTienTu AND @TongTienDen";
					}
				}

				// Tạo SqlDataAdapter và thêm tham số
				using (SqlCommand cmd = new SqlCommand(sql, con))
				{
					if (chkTimNgay.Checked)
					{
						cmd.Parameters.AddWithValue("@NgayBatDau", dtpNgayBD.Value);
						cmd.Parameters.AddWithValue("@NgayKetThuc", dtpNgayKT.Value);
					}

					if (chkTimTongTien.Checked)
					{
						cmd.Parameters.AddWithValue("@TongTienTu", decimal.Parse(numudTienTu.Text));
						cmd.Parameters.AddWithValue("@TongTienDen", decimal.Parse(numudTienDen.Text));
					}

					SqlDataAdapter da = new SqlDataAdapter(cmd);
					DataTable dt = new DataTable();
					da.Fill(dt);

					// Gán dữ liệu vào DataGridView
					dataGridView1.DataSource = dt;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


	}
}
