namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	partial class TronThongKeNhanVien
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
			System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
			System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
			this.chartProduct = new System.Windows.Forms.DataVisualization.Charting.Chart();
			this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
			this.btnShow = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.lbTongTien = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.chartProduct)).BeginInit();
			this.SuspendLayout();
			// 
			// chartProduct
			// 
			chartArea1.Name = "ChartArea1";
			this.chartProduct.ChartAreas.Add(chartArea1);
			legend1.Name = "Legend1";
			this.chartProduct.Legends.Add(legend1);
			this.chartProduct.Location = new System.Drawing.Point(136, 103);
			this.chartProduct.Name = "chartProduct";
			series1.ChartArea = "ChartArea1";
			series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
			series1.Legend = "Legend1";
			series1.Name = "Series1";
			this.chartProduct.Series.Add(series1);
			this.chartProduct.Size = new System.Drawing.Size(468, 300);
			this.chartProduct.TabIndex = 0;
			this.chartProduct.Text = "chart1";
			// 
			// dateTimePicker
			// 
			this.dateTimePicker.Location = new System.Drawing.Point(288, 49);
			this.dateTimePicker.Name = "dateTimePicker";
			this.dateTimePicker.Size = new System.Drawing.Size(200, 20);
			this.dateTimePicker.TabIndex = 1;
			this.dateTimePicker.ValueChanged += new System.EventHandler(this.dateTimePicker_ValueChanged);
			// 
			// btnShow
			// 
			this.btnShow.Location = new System.Drawing.Point(179, 46);
			this.btnShow.Name = "btnShow";
			this.btnShow.Size = new System.Drawing.Size(75, 23);
			this.btnShow.TabIndex = 9;
			this.btnShow.Text = "Hiển thị";
			this.btnShow.UseVisualStyleBackColor = true;
			this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(504, 72);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(115, 13);
			this.label1.TabIndex = 10;
			this.label1.Text = "Tổng Tiền Trong Ngày";
			// 
			// lbTongTien
			// 
			this.lbTongTien.BackColor = System.Drawing.Color.RosyBrown;
			this.lbTongTien.ForeColor = System.Drawing.Color.Black;
			this.lbTongTien.Location = new System.Drawing.Point(644, 63);
			this.lbTongTien.Name = "lbTongTien";
			this.lbTongTien.Size = new System.Drawing.Size(102, 22);
			this.lbTongTien.TabIndex = 11;
			// 
			// TronThongKeNhanVien
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.lbTongTien);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnShow);
			this.Controls.Add(this.dateTimePicker);
			this.Controls.Add(this.chartProduct);
			this.Name = "TronThongKeNhanVien";
			this.Text = "TronThongKeNhanVien";
			this.Load += new System.EventHandler(this.TronThongKeNhanVien_Load);
			((System.ComponentModel.ISupportInitialize)(this.chartProduct)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataVisualization.Charting.Chart chartProduct;
		private System.Windows.Forms.DateTimePicker dateTimePicker;
		private System.Windows.Forms.Button btnShow;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lbTongTien;
	}
}