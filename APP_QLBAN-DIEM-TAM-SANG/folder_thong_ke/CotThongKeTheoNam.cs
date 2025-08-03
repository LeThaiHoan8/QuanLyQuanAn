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

namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	public partial class CotThongKeTheoNam : Form
	{
		public CotThongKeTheoNam()
		{
			InitializeComponent();
		}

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
		// Load ComboBox với danh sách các tháng từ bảng HOADON
		private void loadcombobox1(ComboBox cmb)
		{
			try
			{
				string sql = " SELECT DISTINCT year(NGAY) AS nam FROM HOADON ORDER BY nam";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				System.Data.DataTable dt = new System.Data.DataTable();
				da.Fill(dt);

				cmb.DataSource = dt;
				cmb.DisplayMember = "Nam";
				cmb.ValueMember = "Nam";
			}
			catch
			{
				MessageBox.Show("Không load được ComboBox Năm.");
			}
		}




		private void loaddulieulenbieudocot2()
		{
			try
			{
				// Lấy giá trị tháng từ ComboBox
				if (cmbNam.SelectedValue == null || !int.TryParse(cmbNam.SelectedValue.ToString(), out int selectedYear))
				{
					MessageBox.Show("Vui lòng chọn một tháng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string sql = @"            SELECT month(NGAY) AS Ngay, SUM(TONGTIEN) AS DoanhThu
            FROM HOADON
            WHERE year(NGAY) = @Year
            GROUP BY month(NGAY)
            ORDER BY Ngay";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				da.SelectCommand.Parameters.AddWithValue("@Year", selectedYear);

				System.Data.DataTable dt = new System.Data.DataTable();
				da.Fill(dt);

				// Kiểm tra xem có dữ liệu hay không
				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Không có dữ liệu cho năm này.");
					return;
				}

				// Xóa tất cả dữ liệu và series cũ
				chartCot.Series.Clear();
				chartCot.Titles.Clear();

				// Thêm series "Doanh Thu"
				var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh Thu")
				{
					ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
					Color = Color.Green,
					IsValueShownAsLabel = true // Hiển thị nhãn trên cột
				};

				// Thêm tiêu đề mới cho biểu đồ
				chartCot.Titles.Add($"Biểu đồ doanh thu Năm {selectedYear}");

				// Cấu hình ChartArea
				var chartArea = chartCot.ChartAreas["ChartArea1"];
				chartArea.AxisX.Title = "Tháng";
				chartArea.AxisY.Title = "Doanh Thu (VND)";
				chartArea.AxisX.Interval = 1;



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

		private void loaddulieulenbieudocot3()
		{
			try
			{
				// Lấy giá trị năm từ ComboBox
				if (cmbNam.SelectedValue == null || !int.TryParse(cmbNam.SelectedValue.ToString(), out int selectedYear))
				{
					MessageBox.Show("Vui lòng chọn một năm hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string sql = @"SELECT MONTH(NGAY) AS Thang, SUM(TONGTIEN) AS DoanhThu
                        FROM HOADON
                        WHERE YEAR(NGAY) = @Year
                        GROUP BY MONTH(NGAY)
                        ORDER BY Thang";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				da.SelectCommand.Parameters.AddWithValue("@Year", selectedYear);

				System.Data.DataTable dt = new System.Data.DataTable();
				da.Fill(dt);

				// Tạo mảng dữ liệu 12 tháng, mặc định giá trị là 0
				double[] doanhThuThang = new double[12];

				// Điền dữ liệu vào mảng từ DataTable
				foreach (DataRow row in dt.Rows)
				{
					int thang = Convert.ToInt32(row["Thang"]);
					double doanhThu = Convert.ToDouble(row["DoanhThu"]);
					doanhThuThang[thang - 1] = doanhThu; // Lưu giá trị vào đúng vị trí tháng (index = tháng - 1)
				}

				// Xóa tất cả dữ liệu và series cũ
				chartCot.Series.Clear();
				chartCot.Titles.Clear();

				// Thêm series "Doanh Thu"
				var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh Thu")
				{
					ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
					Color = Color.Green,
					IsValueShownAsLabel = true // Hiển thị nhãn trên cột
				};

				// Thêm tiêu đề mới cho biểu đồ
				chartCot.Titles.Add($"Biểu đồ doanh thu Năm {selectedYear}");


				chartCot.ChartAreas["ChartArea1"].AxisX.Minimum = 1;
				chartCot.ChartAreas["ChartArea1"].AxisX.Maximum = 12;
				chartCot.ChartAreas["ChartArea1"].AxisY.Minimum = 0;
				chartCot.ChartAreas["ChartArea1"].AxisY.Maximum = 10000000;

				var chartArea = chartCot.ChartAreas["ChartArea1"];
				chartArea.AxisX.Title = "Tháng";
				chartArea.AxisY.Title = "Doanh Thu (VND)";
				chartArea.AxisX.Interval = 1;
				chartArea.AxisX.MajorGrid.Enabled = false;
				chartArea.AxisY.MajorGrid.Enabled = false;

				// Thêm series vào biểu đồ
				chartCot.Series.Add(series);

				// Thêm dữ liệu vào series
				for (int i = 0; i < 12; i++)
				{
					int thang = i + 1;
					double doanhThu = doanhThuThang[i];

					var dataPoint = new System.Windows.Forms.DataVisualization.Charting.DataPoint(thang, doanhThu)
					{
						Label = doanhThu > 0 ? doanhThu.ToString("N0") : "", // Hiển thị định dạng tiền tệ nếu có doanh thu
						LabelAngle = 0,
						LabelForeColor = Color.Black,
						Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
					};

					series.Points.Add(dataPoint);
				}

				chartCot.Invalidate(); // Vẽ lại biểu đồ
			}
			catch (Exception exp)
			{
				MessageBox.Show("Có lỗi xảy ra: " + exp.Message);
			}
		}

		private void loaddulieulenbieudocot()
		{
			try
			{
				// Lấy giá trị năm từ ComboBox
				if (cmbNam.SelectedValue == null || !int.TryParse(cmbNam.SelectedValue.ToString(), out int selectedYear))
				{
					MessageBox.Show("Vui lòng chọn một năm hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				string sql = @"SELECT MONTH(NGAY) AS Thang, SUM(TONGTIEN) AS DoanhThu
                FROM HOADON
                WHERE YEAR(NGAY) = @Year
                GROUP BY MONTH(NGAY)
                ORDER BY Thang";

				SqlDataAdapter da = new SqlDataAdapter(sql, con);
				da.SelectCommand.Parameters.AddWithValue("@Year", selectedYear);

				System.Data.DataTable dt = new System.Data.DataTable();
				da.Fill(dt);

				// Tạo mảng dữ liệu 12 tháng, mặc định giá trị là 0
				double[] doanhThuThang = new double[12];

				// Điền dữ liệu vào mảng từ DataTable
				foreach (DataRow row in dt.Rows)
				{
					int thang = Convert.ToInt32(row["Thang"]);
					double doanhThu = Convert.ToDouble(row["DoanhThu"]);
					doanhThuThang[thang - 1] = doanhThu; // Lưu giá trị vào đúng vị trí tháng (index = tháng - 1)
				}

				// Xóa tất cả dữ liệu và series cũ
				chartCot.Series.Clear();
				chartCot.Titles.Clear();

				// Thêm series "Doanh Thu"
				var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh Thu")
				{
					ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
					Color = Color.Green,
					IsValueShownAsLabel = true // Hiển thị nhãn trên cột
				};

				// Thêm tiêu đề mới cho biểu đồ
				chartCot.Titles.Add($"Biểu đồ doanh thu Năm {selectedYear}");

				// Cấu hình ChartArea
				var chartArea = chartCot.ChartAreas["ChartArea1"];
				chartArea.AxisX.Minimum = 1; // Tháng bắt đầu từ 1
				chartArea.AxisX.Maximum = double.NaN;  // Tháng kết thúc là 12
				chartArea.AxisY.Minimum = 0; // Doanh thu bắt đầu từ 0
				chartArea.AxisY.Maximum = double.NaN;  
				
				chartArea.AxisX.Title = "Tháng";
				chartArea.AxisY.Title = "Doanh Thu (VND)";
				chartArea.AxisX.Interval = 1;
				chartArea.AxisX.MajorGrid.Enabled = false;
				chartArea.AxisY.MajorGrid.Enabled = true;

				// Thêm series vào biểu đồ
				chartCot.Series.Add(series);

				// Thêm dữ liệu vào series
				for (int i = 0; i < 12; i++)
				{
					int thang = i + 1;
					double doanhThu = doanhThuThang[i];

					var dataPoint = new System.Windows.Forms.DataVisualization.Charting.DataPoint(thang, doanhThu)
					{
						Label = doanhThu > 0 ? doanhThu.ToString("N0") : "", // Hiển thị định dạng tiền tệ nếu có doanh thu
						LabelAngle = 0,
						LabelForeColor = Color.Black,
						Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
					};

					series.Points.Add(dataPoint);
				}

				chartCot.Invalidate(); // Vẽ lại biểu đồ
			}
			catch (Exception exp)
			{
				MessageBox.Show("Có lỗi xảy ra: " + exp.Message);
			}
		}


		private void btnShow_Click(object sender, EventArgs e)
		{
			//ThongKeDoanhThu_Load(sender, e);
			if (cmbNam.SelectedValue != null) // Kiểm tra xem ComboBox có giá trị hay không
			{

				loaddulieulenbieudocot(); // Gọi hàm tải dữ liệu lên biểu đồ
			}
			else
			{
				MessageBox.Show("Vui lòng chọn một tháng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

	

		private void ThongKeTheoNam_Load(object sender, EventArgs e)
		{
			ketnoicsdl();
			loadcombobox1(cmbNam);
		}
	}
}
