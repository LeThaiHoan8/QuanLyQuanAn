using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	public partial class TronThongKeNhanVien : Form
	{
		public TronThongKeNhanVien()
		{
			InitializeComponent();
		}
		private bool isFormLoaded = false; // Biến cờ để theo dõi trạng thái của form

		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();


		//kết nói csdl
		private void ketnoicsdl()
		{
			try
			{
				con = new SqlConnection(chuoiketnoi);
				con.Open();//con: sqlconnection chức năng mở kết nối csdl cho phép truy cập vô
				MessageBox.Show("Success");
			}
			catch
			{
				MessageBox.Show("Fall");
			}
		}
		private DataTable GetRevenueByEmployee(DateTime date)
		{
			DataTable dataTable = new DataTable();
			try
			{
				// Câu truy vấn doanh thu theo nhân viên
				string query = @"
            SELECT nv.TENNV, SUM(hd.TONGTIEN) AS TotalRevenue
            FROM HOADON hd
            JOIN NHANVIEN nv ON hd.MANV = nv.MANV
            WHERE CAST(hd.NGAY AS DATE) = @Ngay
            GROUP BY nv.TENNV";

				// Tạo đối tượng SqlCommand
				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@Ngay", date.Date);

				// Đọc dữ liệu vào DataTable
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					dataTable.Load(reader);
					
				}		
				
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi lấy dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			
			return dataTable;
		}
		/*	private void UpdatePieChart()
			{
				try
				{
					// Xóa dữ liệu cũ trong biểu đồ
					chartProduct.Series.Clear();

					// Tạo Series mới cho biểu đồ
					Series series = new Series
					{
						Name = "DoanhThuNhanVien",
						ChartType = SeriesChartType.Pie,
						IsValueShownAsLabel = true
					};

					// Lấy ngày từ DateTimePicker
					DateTime selectedDate = dateTimePicker.Value;
					DateTime today = DateTime.Now.Date;

					// Chỉ kiểm tra ngày nếu form đã được tải
					if (isFormLoaded && selectedDate > today)
					{
						MessageBox.Show("Ngày được chọn không hợp lệ! Vui lòng chọn ngày không lớn hơn ngày hiện tại.",
										"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}

					// Lấy dữ liệu doanh thu từ cơ sở dữ liệu
					DataTable data = GetRevenueByEmployee(selectedDate);

					// Biến lưu tổng doanh thu
					decimal TongTien = 0;

					// Thêm dữ liệu vào biểu đồ
					foreach (DataRow row in data.Rows)
					{
						string employeeName = row["TENNV"].ToString();
						decimal totalRevenue = Convert.ToDecimal(row["TotalRevenue"]);
						TongTien += totalRevenue; // Cộng dồn doanh thu
						series.Points.AddXY(employeeName, totalRevenue);
					}

					// Thêm Series vào biểu đồ
					chartProduct.Series.Add(series);

					// Cấu hình biểu đồ
					chartProduct.ChartAreas[0].Area3DStyle.Enable3D = true; // Hiển thị 3D
					chartProduct.Legends[0].Enabled = true; // Bật chú thích

					CultureInfo culture = new CultureInfo("vi-VN");
					lbTongTien.Text = TongTien.ToString("C", culture);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi khi cập nhật biểu đồ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
	*/

		private void UpdatePieChart()
		{
			try
			{
				// Lấy ngày từ DateTimePicker
				DateTime selectedDate = dateTimePicker.Value;
				DateTime tomorrow = DateTime.Now.Date.AddDays(1); // Ngày hiện tại + 1 ngày

				// Chỉ kiểm tra ngày nếu form đã được tải
				if (isFormLoaded && selectedDate >= tomorrow)
				{
					MessageBox.Show("Ngày được chọn không hợp lệ! Vui lòng chọn ngày không lớn hơn ngày hiện tại.",
									"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// Xóa dữ liệu cũ trong biểu đồ
				chartProduct.Series.Clear();
				chartProduct.Titles.Clear(); // Xóa mọi tiêu đề trước đó

				// Tạo Series mới cho biểu đồ
				Series series = new Series
				{
					Name = "DoanhThuNhanVien",
					ChartType = SeriesChartType.Pie,
					IsValueShownAsLabel = true
				};

				// Lấy dữ liệu doanh thu từ cơ sở dữ liệu
				DataTable data = GetRevenueByEmployee(selectedDate);

				if (data.Rows.Count == 0)
				{
					// Nếu không có dữ liệu, hiển thị thông báo trên biểu đồ
					chartProduct.Titles.Add("Ngày này không có hóa đơn");
					chartProduct.Titles[0].Font = new Font("Arial", 16, FontStyle.Bold);
					chartProduct.Titles[0].ForeColor = Color.Red;
					chartProduct.ChartAreas[0].RecalculateAxesScale(); // Đảm bảo trục biểu đồ được cập nhật
					lbTongTien.Text = "0 VNĐ";
					return;
				}

				// Biến lưu tổng doanh thu
				decimal TongTien = 0;

				// Thêm dữ liệu vào biểu đồ
				foreach (DataRow row in data.Rows)
				{
					string employeeName = row["TENNV"].ToString();
					decimal totalRevenue = Convert.ToDecimal(row["TotalRevenue"]);
					TongTien += totalRevenue; // Cộng dồn doanh thu
					series.Points.AddXY(employeeName, totalRevenue);
				}

				// Thêm Series vào biểu đồ
				chartProduct.Series.Add(series);

				// Cấu hình biểu đồ
				chartProduct.ChartAreas[0].Area3DStyle.Enable3D = true; // Hiển thị 3D
				chartProduct.Legends[0].Enabled = true; // Bật chú thích

				// Hiển thị tổng doanh thu
				CultureInfo culture = new CultureInfo("vi-VN");
				lbTongTien.Text = TongTien.ToString("C", culture);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi cập nhật biểu đồ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


		private void TronThongKeNhanVien_Load(object sender, EventArgs e)
		{
			ketnoicsdl();
			UpdatePieChart(); 
			isFormLoaded = true; // Đánh dấu rằng form đã được tải
		}

		private void dateTimePicker_ValueChanged(object sender, EventArgs e)
		{
			UpdatePieChart();
		}

		private void btnShow_Click(object sender, EventArgs e)
		{
			UpdatePieChart();
		}



	}
}
