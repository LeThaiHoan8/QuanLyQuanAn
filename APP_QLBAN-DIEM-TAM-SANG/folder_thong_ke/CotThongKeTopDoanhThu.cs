using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	public partial class CotThongKeTopDoanhThu : Form
	{
		public CotThongKeTopDoanhThu()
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

		private void LoadTopComboBox()
		{
			// Thêm các giá trị vào ComboBox
			var topValues = new List<int> {1,3, 5,7,10,13, 15 };
			cmbTopDT.DataSource = topValues;
		}

		private void CotThongKeTopDoanhThu_Load(object sender, EventArgs e)
		{
			ketnoicsdl();
			LoadTopComboBox();
		}

		private void btnShow_Click(object sender, EventArgs e)
		{
			LoadTopDoanhThu();
		}

		private void LoadTopDoanhThu()
		{
			try
			{
				// Lấy giá trị top từ ComboBox
				int topValue = cmbTopDT.SelectedValue != null ? Convert.ToInt32(cmbTopDT.SelectedValue) : 5;

				// Truy vấn top doanh thu từ bảng HOADON
				string query = $@"
                SELECT TOP (@TopValue)
                    MAHD AS MaHoaDon,
                    TONGTIEN AS TongTien
                FROM HOADON
                WHERE TRANGTHAI = 'Ðã thanh toán'
                ORDER BY TONGTIEN DESC";

				using (SqlDataAdapter da = new SqlDataAdapter(query, con))
				{
					da.SelectCommand.Parameters.AddWithValue("@TopValue", topValue);

					DataTable dt = new DataTable();
					da.Fill(dt);

					// Kiểm tra nếu không có dữ liệu
					if (dt.Rows.Count == 0)
					{
						MessageBox.Show("Không có dữ liệu doanh thu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
			chartCot.Titles.Add($"Top hóa đơn doanh thu cao nhất");

			// Cấu hình trục và vùng biểu đồ
			var chartArea = chartCot.ChartAreas["ChartArea1"];
			chartArea.AxisX.Title = "Hóa đơn";
			chartArea.AxisY.Title = "Tổng tiền (VNĐ) ";
			chartArea.AxisX.Interval = 1;
			chartArea.AxisX.MajorGrid.Enabled = false;
			chartArea.AxisY.MajorGrid.Enabled = false;

			// Tạo Series
			var series = new Series("Doanh thu")
			{
				ChartType = SeriesChartType.Column,
				Color = Color.CornflowerBlue,
				IsValueShownAsLabel = true,
				Font = new Font("Arial", 10, FontStyle.Bold)
			};

			// Thêm dữ liệu vào Series
			foreach (DataRow row in dt.Rows)
			{
				string invoiceId = row["MaHoaDon"].ToString();
				double revenue = Convert.ToDouble(row["TongTien"]);

				series.Points.AddXY(invoiceId, revenue);
			}

			chartCot.Series.Add(series);
			chartCot.Invalidate(); // Cập nhật biểu đồ
		}
	}
}
