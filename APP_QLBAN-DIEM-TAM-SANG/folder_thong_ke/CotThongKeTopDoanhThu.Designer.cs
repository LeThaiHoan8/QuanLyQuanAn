namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	partial class CotThongKeTopDoanhThu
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
			System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
			System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
			System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
			this.btnShow = new System.Windows.Forms.Button();
			this.chartCot = new System.Windows.Forms.DataVisualization.Charting.Chart();
			this.label1 = new System.Windows.Forms.Label();
			this.cmbTopDT = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).BeginInit();
			this.SuspendLayout();
			// 
			// btnShow
			// 
			this.btnShow.Location = new System.Drawing.Point(149, 20);
			this.btnShow.Name = "btnShow";
			this.btnShow.Size = new System.Drawing.Size(75, 23);
			this.btnShow.TabIndex = 70;
			this.btnShow.Text = "Hiển thị";
			this.btnShow.UseVisualStyleBackColor = true;
			this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
			// 
			// chartCot
			// 
			chartArea2.Name = "ChartArea1";
			this.chartCot.ChartAreas.Add(chartArea2);
			legend2.Name = "Legend1";
			this.chartCot.Legends.Add(legend2);
			this.chartCot.Location = new System.Drawing.Point(50, 62);
			this.chartCot.Name = "chartCot";
			series2.ChartArea = "ChartArea1";
			series2.Legend = "Legend1";
			series2.Name = "Series1";
			this.chartCot.Series.Add(series2);
			this.chartCot.Size = new System.Drawing.Size(1049, 374);
			this.chartCot.TabIndex = 69;
			this.chartCot.Text = "chart1";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(241, 25);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(131, 13);
			this.label1.TabIndex = 62;
			this.label1.Text = "Top Doanh Thu Cao Nhất";
			// 
			// cmbTopDT
			// 
			this.cmbTopDT.FormattingEnabled = true;
			this.cmbTopDT.Items.AddRange(new object[] {
            "5",
            "10",
            "15",
            "20",
            "30",
            "50",
            "70",
            "100"});
			this.cmbTopDT.Location = new System.Drawing.Point(378, 22);
			this.cmbTopDT.Name = "cmbTopDT";
			this.cmbTopDT.Size = new System.Drawing.Size(121, 21);
			this.cmbTopDT.TabIndex = 61;
			// 
			// CotThongKeTopDoanhThu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1156, 461);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cmbTopDT);
			this.Controls.Add(this.btnShow);
			this.Controls.Add(this.chartCot);
			this.Name = "CotThongKeTopDoanhThu";
			this.Text = "CotThongKeTopDoanhThu";
			this.Load += new System.EventHandler(this.CotThongKeTopDoanhThu_Load);
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btnShow;
		private System.Windows.Forms.DataVisualization.Charting.Chart chartCot;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cmbTopDT;
	}
}