using Microsoft.Office.Interop.Excel;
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
//thư viện vẽ biểu đồ

using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Linq.Expressions;
using DataTable = System.Data.DataTable;



namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	public partial class CotThongKeTheoThang : Form
	{
		string chuoiketnoi = "Data Source=LAPTOP-HK1PT9J5;Initial Catalog=QUAN_LY_BAN_DIEM_TAM_SANG;Integrated Security=True;TrustServerCertificate=True";

		SqlConnection con = new SqlConnection();
		public CotThongKeTheoThang()
		{
			InitializeComponent();
		}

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

	

	
	/*	private void loaddulieulenbieudocot()
		{
			try
			{
				// Lấy giá trị tháng từ ComboBox
				if (cmbThang.SelectedValue == null || !int.TryParse(cmbThang.SelectedValue.ToString(), out int selectedMonth))
				{
					MessageBox.Show("Vui lòng chọn một tháng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string sql = @"
				SELECT DAY(NGAY) AS Ngay, SUM(TONGTIEN) AS DoanhThu
				FROM HOADON
				WHERE MONTH(NGAY) = @Month
				GROUP BY DAY(NGAY)
				ORDER BY Ngay";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				da.SelectCommand.Parameters.AddWithValue("@Month", selectedMonth);

				System.Data.DataTable dt = new System.Data.DataTable();
				da.Fill(dt);

				// Kiểm tra xem có dữ liệu hay không
				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Không có dữ liệu cho tháng này.");
					return;
				}

				// Xóa tất cả dữ liệu và series cũ
				chartCot.Series.Clear();
				chartCot.Titles.Clear();

				

				var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh Thu")
				{
					ChartType = SeriesChartType.Column,
					Color = Color.Green,
					IsValueShownAsLabel = true,
					Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
				};

				chartCot.Titles.Add($"Biểu đồ doanh thu tháng {selectedMonth}");

				//chartCot.Series["Series1"].ChartType = SeriesChartType.Line;
				//chartCot.Series["Series1"].BorderWidth=20;

				chartCot.ChartAreas["ChartArea1"].AxisX.Minimum = 1;
				chartCot.ChartAreas["ChartArea1"].AxisX.Maximum = 30;
				chartCot.ChartAreas["ChartArea1"].AxisY.Minimum = 0;
				chartCot.ChartAreas["ChartArea1"].AxisY.Maximum = 10000000;

				var chartArea = chartCot.ChartAreas["ChartArea1"];
				chartArea.AxisX.Title = "Ngày";
				chartArea.AxisY.Title = "Doanh Thu (VND)";
				//chartArea.AxisX.Interval = 1;
				chartArea.AxisX.MajorGrid.Enabled = false;
				chartArea.AxisY.MajorGrid.Enabled = false;





				// Thêm một series mới vào biểu đồ
				chartCot.Series.Add(series);
			

				// Thêm dữ liệu vào series
				foreach (DataRow row in dt.Rows)
				{
					int ngay = Convert.ToInt32(row["Ngay"]);
					double doanhThu = Convert.ToDouble(row["DoanhThu"]);

					var dataPoint = new System.Windows.Forms.DataVisualization.Charting.DataPoint(ngay, doanhThu)
					{
						Label = doanhThu.ToString("N0"), // Hiển thị định dạng tiền tệ
						LabelAngle = 0,
						LabelForeColor = Color.Black,
						Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
					};
					series.Points.Add(dataPoint);
				}

				//chartCot.Series.Add(series);
				chartCot.Invalidate(); // Vẽ lại biểu đồ
			}
			catch (Exception exp)
			{
				MessageBox.Show("Có lỗi xảy ra: " + exp.Message);
			}
		}


		private void loadcombobox1(ComboBox cmb)
		{
			try
			{
				string sql = "SELECT DISTINCT MONTH(NGAY) AS Thang FROM HOADON WHERE MONTH(NGAY) > 0 ORDER BY Thang";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cmb.DataSource = dt;
				cmb.DisplayMember = "Thang";
				cmb.ValueMember = "Thang";
			}
			catch
			{
				MessageBox.Show("Không tải được danh sách tháng.");
			}
		}
*/

		private void btnShow_Click(object sender, EventArgs e)
		{
			
			LoadDataToChart();
		}

		private void ThongKeDoanhThu_Load(object sender, EventArgs e)
		{
			ketnoicsdl();
			//loadcombobox1(cmbThang);
			LoadComboBoxMonths();

			// Đăng ký sự kiện SelectedIndexChanged cho ComboBox
			//	cmbThang.SelectedIndexChanged += cmbThang_SelectedIndexChanged;
		}


		private void LoadDataToChart()
		{
			try
			{
				if (cmbThang.SelectedValue == null || !int.TryParse(cmbThang.SelectedValue.ToString(), out int selectedMonth) || selectedMonth <= 0)
				{
					MessageBox.Show("Vui lòng chọn một tháng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string query = @"
            SELECT DAY(NGAY) AS Ngay, SUM(TONGTIEN) AS DoanhThu
            FROM HOADON
            WHERE MONTH(NGAY) = @Month
            GROUP BY DAY(NGAY)
            ORDER BY Ngay";

				using (SqlDataAdapter da = new SqlDataAdapter(query, con))
				{
					da.SelectCommand.Parameters.AddWithValue("@Month", selectedMonth);
					DataTable dt = new DataTable();
					da.Fill(dt);

					if (dt.Rows.Count == 0)
					{
						MessageBox.Show("Không có dữ liệu cho tháng này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						return;
					}

					DisplayChart(dt, selectedMonth);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void DisplayChart1(DataTable dt, int month)
		{
			// Xóa dữ liệu cũ
			chartCot.Series.Clear();
			chartCot.Titles.Clear();

			// Thêm tiêu đề biểu đồ
			chartCot.Titles.Add($"Biểu đồ doanh thu tháng {month}");

			chartCot.ChartAreas["ChartArea1"].AxisX.Minimum = 1;
			chartCot.ChartAreas["ChartArea1"].AxisX.Maximum = 30;
			chartCot.ChartAreas["ChartArea1"].AxisY.Minimum = 0;
			chartCot.ChartAreas["ChartArea1"].AxisY.Maximum = 100000;

			// Cấu hình trục và vùng biểu đồ
			var chartArea = chartCot.ChartAreas["ChartArea1"];
			chartArea.AxisX.Title = "Ngày";
			chartArea.AxisY.Title = "Doanh Thu (VND)";
			chartArea.AxisX.Interval = 1;
			chartArea.AxisX.MajorGrid.Enabled = false;
			chartArea.AxisY.MajorGrid.Enabled = false;

			// Thêm dữ liệu vào series
			var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh Thu")
			{
				ChartType = SeriesChartType.Column,
				Color = Color.Green,
				BorderWidth = 20,
				IsValueShownAsLabel = true,
				Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold),
				["PointWidth"] = "0.6" // Đặt độ rộng cột
			};

			foreach (DataRow row in dt.Rows)
			{
				int day = Convert.ToInt32(row["Ngay"]);
				double revenue = Convert.ToDouble(row["DoanhThu"]);
				series.Points.AddXY(day, revenue);
			}

			chartCot.Series.Add(series);
			chartCot.Invalidate();
		}

		private void DisplayChart(DataTable dt, int month)
		{
			// Xóa dữ liệu cũ
			chartCot.Series.Clear();
			chartCot.Titles.Clear();
			chartCot.ChartAreas["ChartArea1"].AxisX.CustomLabels.Clear();

			// Thêm tiêu đề biểu đồ
			chartCot.Titles.Add($"Biểu đồ doanh thu tháng {month}");

			// Cấu hình trục và vùng biểu đồ
			var chartArea = chartCot.ChartAreas["ChartArea1"];
			chartArea.AxisX.Minimum = double.NaN; // Tự động xác định giá trị nhỏ nhất
			chartArea.AxisX.Maximum = double.NaN; // Tự động xác định giá trị lớn nhất
			chartArea.AxisY.Minimum = 0; // Giá trị nhỏ nhất trên trục Y
			//chartArea.AxisY.Maximum = 10000000; // Giá trị lớn nhất trên trục Y (có thể tùy chỉnh)
			chartArea.AxisX.Title = "Ngày";
			chartArea.AxisY.Title = "Doanh Thu (VND)";
			//chartArea.AxisX.Interval = 1;
			chartArea.AxisX.MajorGrid.Enabled = false;
			chartArea.AxisY.MajorGrid.Enabled = false;

			// Tạo Series mới
			var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh Thu")
			{
				ChartType = SeriesChartType.Column,
				Color = Color.Green,
				//BorderWidth = 20,
				IsValueShownAsLabel = true,
				Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold),
				["PointWidth"] = "0.2" // Đặt độ rộng cột
			};

			// Thêm dữ liệu vào series
			foreach (DataRow row in dt.Rows)
			{
				int day = Convert.ToInt32(row["Ngay"]);
				double revenue = Convert.ToDouble(row["DoanhThu"]);

				// Chỉ thêm điểm nếu có dữ liệu
				series.Points.AddXY(day, revenue);

				// Thêm nhãn trục X chỉ cho ngày có dữ liệu
				chartArea.AxisX.CustomLabels.Add(
					day - 0.5, day + 0.5, day.ToString()); // Vị trí và nhãn trục
			}

			chartCot.Series.Add(series);
			chartCot.Invalidate(); // Cập nhật biểu đồ
		}

		private void LoadComboBoxMonths()
		{
			try
			{
				string query = "SELECT DISTINCT MONTH(NGAY) AS Thang FROM HOADON WHERE MONTH(NGAY) > 0 ORDER BY Thang";

				using (SqlDataAdapter da = new SqlDataAdapter(query, con))
				{
					DataTable dt = new DataTable();
					da.Fill(dt);

					if (dt.Rows.Count == 0)
					{
						MessageBox.Show("Không tìm thấy tháng nào trong cơ sở dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						return;
					}

					cmbThang.DataSource = dt;
					cmbThang.DisplayMember = "Thang";
					cmbThang.ValueMember = "Thang";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi khi tải ComboBox: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}


	}
}
