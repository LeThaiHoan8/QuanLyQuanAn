namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	partial class CotThongKeTheoThang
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
			System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
			this.chartCot = new System.Windows.Forms.DataVisualization.Charting.Chart();
			this.cmbThang = new System.Windows.Forms.ComboBox();
			this.btnShow = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).BeginInit();
			this.SuspendLayout();
			// 
			// chartCot
			// 
			chartArea1.Name = "ChartArea1";
			this.chartCot.ChartAreas.Add(chartArea1);
			legend1.Name = "Legend1";
			this.chartCot.Legends.Add(legend1);
			this.chartCot.Location = new System.Drawing.Point(12, 57);
			this.chartCot.Name = "chartCot";
			series1.ChartArea = "ChartArea1";
			series1.Legend = "Legend1";
			series1.Name = "Series1";
			this.chartCot.Series.Add(series1);
			this.chartCot.Size = new System.Drawing.Size(925, 343);
			this.chartCot.TabIndex = 0;
			this.chartCot.Text = "chart1";
			title1.Name = "Biểu Đồ Doanh Thu Theo Ngày";
			this.chartCot.Titles.Add(title1);
			// 
			// cmbThang
			// 
			this.cmbThang.FormattingEnabled = true;
			this.cmbThang.Location = new System.Drawing.Point(521, 12);
			this.cmbThang.Name = "cmbThang";
			this.cmbThang.Size = new System.Drawing.Size(121, 21);
			this.cmbThang.TabIndex = 5;
			// 
			// btnShow
			// 
			this.btnShow.Location = new System.Drawing.Point(340, 12);
			this.btnShow.Name = "btnShow";
			this.btnShow.Size = new System.Drawing.Size(75, 23);
			this.btnShow.TabIndex = 4;
			this.btnShow.Text = "Hiển thị";
			this.btnShow.UseVisualStyleBackColor = true;
			this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(468, 15);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(38, 13);
			this.label1.TabIndex = 6;
			this.label1.Text = "Tháng";
			// 
			// ThongKeDoanhThu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(949, 437);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cmbThang);
			this.Controls.Add(this.btnShow);
			this.Controls.Add(this.chartCot);
			this.Name = "ThongKeDoanhThu";
			this.Text = "ThongKeDoanhThu";
			this.Load += new System.EventHandler(this.ThongKeDoanhThu_Load);
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataVisualization.Charting.Chart chartCot;
		private System.Windows.Forms.ComboBox cmbThang;
		private System.Windows.Forms.Button btnShow;
		private System.Windows.Forms.Label label1;
	}
}