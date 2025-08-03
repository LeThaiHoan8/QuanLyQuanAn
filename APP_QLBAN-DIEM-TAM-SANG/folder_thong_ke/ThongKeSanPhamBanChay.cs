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
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	public partial class ThongKeSanPhamBanChay : Form
	{
		public ThongKeSanPhamBanChay()
		{
			InitializeComponent();
		}


		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();


		private void ketnoicsdl()
		{
			try
			{
				con = new SqlConnection(chuoiketnoi);
				con.Open();
				MessageBox.Show("Kết nối thành công!");
			}
			catch
			{
				MessageBox.Show("Kết nối thất bại!");
			}
		}

		private void ThongKeSanPhamBanChay_Load(object sender, EventArgs e)
		{
			ketnoicsdl();
			LoadTopComboBox();



			/*LoadComboBoxMonths();
			LoadComboBoxYears();*/

			/*dtpNgayBD.Value = DateTime.Now.AddMonths(-1);
			dtpNgayKT.Value = DateTime.Now;*/
		}

		private void btnShow_Click(object sender, EventArgs e)
		{
			/*TopSPBanChay();
			TopSPBanChay2();*/

			if (chkTimNgay.Checked)
			{
				// Nếu chọn tìm theo ngày
				TopSPBanChay();
			}
			else if (chkTimSP.Checked)
			{
				// Nếu chọn tìm theo sản phẩm
				TopSPBanChay2();
			}
			else
			{
				// Nếu không chọn checkbox nào
				MessageBox.Show("Vui lòng chọn điều kiện tìm kiếm (Theo ngày hoặc Theo sản phẩm).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		private void LoadTopComboBox()
		{
			// Thêm các giá trị vào ComboBox
			var topValues = new List<int> { 5, 10, 15, 20, 30, 50, 70, 100 };
			cmbTopSP.DataSource = topValues;
		}

		




		private void TopSPBanChay()
		{
			try
			{
				// Lấy giá trị từ DateTimePicker
				DateTime startDate = dtpNgayBD.Value.Date;
				DateTime endDate = dtpNgayKT.Value.Date;
				DateTime today = DateTime.Now.Date;

				if (startDate > endDate)
				{
					MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
					return;
				}

				// Kiểm tra ngày bắt đầu và ngày kết thúc lớn hơn ngày hiện tại
				if (startDate > today || endDate > today)
				{
					MessageBox.Show("Ngày bắt đầu hoặc ngày kết thúc không được lớn hơn ngày hiện tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				// Truy vấn sản phẩm bán chạy nhất
				string query = @"
                    SELECT 
                        SP.TENMON AS TenSanPham,
                        SUM(OM.SOLUONG) AS SoLuongBan
                    FROM ORDER_MON OM
                    JOIN SANPHAM SP ON OM.MASP = SP.MASP
                    JOIN HOADON HD ON OM.MAHD = HD.MAHD
                    WHERE HD.NGAY BETWEEN @StartDate AND @EndDate
                    GROUP BY SP.TENMON
                    ORDER BY SoLuongBan DESC";

				using (SqlDataAdapter da = new SqlDataAdapter(query, con))
				{
					da.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
					da.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);
					DataTable dt = new DataTable();
					da.Fill(dt);

					if (dt.Rows.Count == 0)
					{
						MessageBox.Show("Không có dữ liệu cho khoảng thời gian này.");
						return;
					}

					// Hiển thị dữ liệu lên biểu đồ
					DisplayChart(dt, startDate, endDate);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
			}
		}

	
		private void TopSPBanChay2()
		{
			try
			{
				// Lấy giá trị top từ ComboBox
				int topValue = cmbTopSP.SelectedValue != null ? Convert.ToInt32(cmbTopSP.SelectedValue) : 5;

				// Truy vấn sản phẩm bán chạy nhất với TOP không ràng buộc ngày tháng
				string query = $@"
            SELECT TOP (@TopValue)
                SP.TENMON AS TenSanPham,
                SUM(OM.SOLUONG) AS SoLuongBan
            FROM ORDER_MON OM
            JOIN SANPHAM SP ON OM.MASP = SP.MASP
            JOIN HOADON HD ON OM.MAHD = HD.MAHD
            GROUP BY SP.TENMON
            ORDER BY SoLuongBan DESC";

				using (SqlDataAdapter da = new SqlDataAdapter(query, con))
				{
					da.SelectCommand.Parameters.AddWithValue("@TopValue", topValue);

					DataTable dt = new DataTable();
					da.Fill(dt);

					// Kiểm tra nếu không có dữ liệu
					if (dt.Rows.Count == 0)
					{
						MessageBox.Show("Không có dữ liệu sản phẩm bán chạy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						return;
					}

					// Hiển thị dữ liệu lên biểu đồ
					DisplayChart(dt);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
			}
		}
		private void DisplayChart(DataTable dt)
		{
			// Xóa dữ liệu cũ
			chartCot.Series.Clear();
			chartCot.Titles.Clear();

			// Thêm tiêu đề biểu đồ
			chartCot.Titles.Add($"Top sản phẩm bán chạy nhất");

			// Cấu hình trục và vùng biểu đồ
			var chartArea = chartCot.ChartAreas["ChartArea1"];
			chartArea.AxisX.Title = "Sản phẩm";
			chartArea.AxisY.Title = "Số lượng bán";
			chartArea.AxisX.Interval = 1;
			chartArea.AxisX.MajorGrid.Enabled = false;
			chartArea.AxisY.MajorGrid.Enabled = false;

			// Tạo Series
			var series = new Series("Sản phẩm")
			{
				ChartType = SeriesChartType.Column,
				Color = Color.ForestGreen,
				IsValueShownAsLabel = true,
				Font = new Font("Arial", 10, FontStyle.Bold)
			};

			// Thêm dữ liệu vào Series
			foreach (DataRow row in dt.Rows)
			{
				string productName = row["TenSanPham"].ToString();
				double quantity = Convert.ToDouble(row["SoLuongBan"]);

				series.Points.AddXY(productName, quantity);
			}

			chartCot.Series.Add(series);
			chartCot.Invalidate(); // Cập nhật biểu đồ
		}

		private void DisplayChart(DataTable dt, DateTime startDate, DateTime endDate)
		{
			// Xóa dữ liệu cũ
			chartCot.Series.Clear();
			chartCot.Titles.Clear();

			// Thêm tiêu đề biểu đồ
			chartCot.Titles.Add($"Top sản phẩm bán chạy nhất từ {startDate:dd/MM/yyyy} đến {endDate:dd/MM/yyyy}");

			// Cấu hình trục và vùng biểu đồ
			var chartArea = chartCot.ChartAreas["ChartArea1"];
			chartArea.AxisX.Title = "Sản phẩm";
			chartArea.AxisY.Title = "Số lượng bán";
			chartArea.AxisX.Interval = 1;
			chartArea.AxisX.MajorGrid.Enabled = false;
			chartArea.AxisY.MajorGrid.Enabled = false;

			// Tạo Series
			var series = new Series("Sản phẩm")
			{
				ChartType = SeriesChartType.Column,
				Color = Color.ForestGreen,
				IsValueShownAsLabel = true,
				Font = new Font("Arial", 10, FontStyle.Bold)
			};

			// Thêm dữ liệu vào Series
			foreach (DataRow row in dt.Rows)
			{
				string productName = row["TenSanPham"].ToString();
				double quantity = Convert.ToDouble(row["SoLuongBan"]);

				series.Points.AddXY(productName, quantity);
			}

			chartCot.Series.Add(series);
			chartCot.Invalidate(); // Cập nhật biểu đồ
		}

		private void chkTimNgay_CheckedChanged(object sender, EventArgs e)
		{
			//đoạn nàu dùng để ẩn hiện các nút 
			if (chkTimNgay.Checked == true)
			{
			

				pnTimSP.Visible = false;
			}
			else
			{
				

				pnTimSP.Visible = true; ;
			}
		}

		private void chkTimSP_CheckedChanged(object sender, EventArgs e)
		{
			//đoạn nàu dùng để ẩn hiện các nút 
			if (chkTimSP.Checked == true)
			{


				pnTimNgay.Visible = false;
			}
			else
			{


				pnTimNgay.Visible = true; ;
			}
		}

		#region ham backup
		/*	private void LoadComboBoxMonths()
			{
				try
				{
					string query = "SELECT DISTINCT MONTH(NGAY) AS Thang FROM HOADON ORDER BY Thang";
					SqlDataAdapter da = new SqlDataAdapter(query, con);
					DataTable dt = new DataTable();
					da.Fill(dt);

					cmbThang.DataSource = dt;
					cmbThang.DisplayMember = "Thang";
					cmbThang.ValueMember = "Thang";
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi khi tải danh sách tháng: {ex.Message}");
				}
			}

			private void LoadComboBoxYears()
			{
				try
				{
					string query = "SELECT DISTINCT YEAR(NGAY) AS Nam FROM HOADON ORDER BY Nam";
					SqlDataAdapter da = new SqlDataAdapter(query, con);
					DataTable dt = new DataTable();
					da.Fill(dt);

					cmbNam.DataSource = dt;
					cmbNam.DisplayMember = "Nam";
					cmbNam.ValueMember = "Nam";
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi khi tải danh sách năm: {ex.Message}");
				}
			}*/

		/*	private void LoadTopSellingProducts1()
			{
				try
				{
					// Lấy giá trị tháng và năm từ ComboBox
					if (cmbThang.SelectedValue == null || !int.TryParse(cmbThang.SelectedValue.ToString(), out int selectedMonth) || selectedMonth <= 0 ||
						cmbNam.SelectedValue == null || !int.TryParse(cmbNam.SelectedValue.ToString(), out int selectedYear) || selectedYear <= 0)
					{
						MessageBox.Show("Vui lòng chọn tháng và năm hợp lệ.");
						return;
					}

					// Truy vấn sản phẩm bán chạy nhất
					string query = @"
				SELECT 
					SP.TENMON AS TenSanPham,
					SUM(OM.SOLUONG) AS SoLuongBan
				FROM ORDER_MON OM
				JOIN SANPHAM SP ON OM.MASP = SP.MASP
				JOIN HOADON HD ON OM.MAHD = HD.MAHD
				WHERE MONTH(HD.NGAY) = @Month AND YEAR(HD.NGAY) = @Year
				GROUP BY SP.TENMON
				ORDER BY SoLuongBan DESC";

					using (SqlDataAdapter da = new SqlDataAdapter(query, con))
					{
						da.SelectCommand.Parameters.AddWithValue("@Month", selectedMonth);
						da.SelectCommand.Parameters.AddWithValue("@Year", selectedYear);
						DataTable dt = new DataTable();
						da.Fill(dt);

						if (dt.Rows.Count == 0)
						{
							MessageBox.Show("Không có dữ liệu cho tháng và năm này.");
							return;
						}

						// Hiển thị dữ liệu lên biểu đồ hoặc bảng
						DisplayChart(dt, selectedMonth, selectedYear);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
				}
			}*/

		/*	private void DisplayChart1(DataTable dt, int month, int year)
	{
		// Xóa dữ liệu cũ
		chartCot.Series.Clear();
		chartCot.Titles.Clear();

		// Thêm tiêu đề biểu đồ
		chartCot.Titles.Add($"Top sản phẩm bán chạy nhất - Tháng {month}/{year}");

		// Cấu hình trục và vùng biểu đồ
		var chartArea = chartCot.ChartAreas["ChartArea1"];
		chartArea.AxisX.Title = "Sản phẩm";
		chartArea.AxisY.Title = "Số lượng bán";
		chartArea.AxisX.Interval = 1;
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisY.MajorGrid.Enabled = false;

		// Tạo Series
		var series = new Series("Sản phẩm")
		{
			ChartType = SeriesChartType.Column,
			Color = Color.Blue,
			IsValueShownAsLabel = true,
			Font = new Font("Arial", 10, FontStyle.Bold)
		};

		// Thêm dữ liệu vào Series
		foreach (DataRow row in dt.Rows)
		{
			string productName = row["TenSanPham"].ToString();
			double quantity = Convert.ToDouble(row["SoLuongBan"]);

			series.Points.AddXY(productName, quantity);
		}

		chartCot.Series.Add(series);
		chartCot.Invalidate(); // Cập nhật biểu đồ
	}
*/

		/*	private void TopSPBanChay2()
		{
			try
			{
				DateTime startDate = dtpNgayBD.Value.Date;
				DateTime endDate = dtpNgayKT.Value.Date;
				DateTime today = DateTime.Now.Date;



				// Lấy giá trị top từ ComboBox
				int topValue = cmbTopSP.SelectedValue != null ? Convert.ToInt32(cmbTopSP.SelectedValue) : 5;



				// Truy vấn sản phẩm bán chạy nhất với TOP
				string query = $@"
			SELECT TOP (@TopValue)
				SP.TENMON AS TenSanPham,
				SUM(OM.SOLUONG) AS SoLuongBan
			FROM ORDER_MON OM
			JOIN SANPHAM SP ON OM.MASP = SP.MASP
			JOIN HOADON HD ON OM.MAHD = HD.MAHD

			GROUP BY SP.TENMON
			ORDER BY SoLuongBan DESC";

				using (SqlDataAdapter da = new SqlDataAdapter(query, con))
				{
					da.SelectCommand.Parameters.AddWithValue("@TopValue", topValue);

					DataTable dt = new DataTable();
					da.Fill(dt);

					DisplayChart(dt, startDate, endDate);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
			}
		}
*/


		#endregion

	}
}

