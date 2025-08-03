namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	partial class CotThongKeTheoNam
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
			System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
			this.label1 = new System.Windows.Forms.Label();
			this.cmbNam = new System.Windows.Forms.ComboBox();
			this.btnShow = new System.Windows.Forms.Button();
			this.chartCot = new System.Windows.Forms.DataVisualization.Charting.Chart();
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(394, 34);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(29, 13);
			this.label1.TabIndex = 10;
			this.label1.Text = "Năm";
			// 
			// cmbNam
			// 
			this.cmbNam.FormattingEnabled = true;
			this.cmbNam.Location = new System.Drawing.Point(447, 31);
			this.cmbNam.Name = "cmbNam";
			this.cmbNam.Size = new System.Drawing.Size(121, 21);
			this.cmbNam.TabIndex = 9;
			// 
			// btnShow
			// 
			this.btnShow.Location = new System.Drawing.Point(266, 31);
			this.btnShow.Name = "btnShow";
			this.btnShow.Size = new System.Drawing.Size(75, 23);
			this.btnShow.TabIndex = 8;
			this.btnShow.Text = "Hiển thị";
			this.btnShow.UseVisualStyleBackColor = true;
			this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
			// 
			// chartCot
			// 
			chartArea1.Name = "ChartArea1";
			this.chartCot.ChartAreas.Add(chartArea1);
			legend1.Name = "Legend1";
			this.chartCot.Legends.Add(legend1);
			this.chartCot.Location = new System.Drawing.Point(12, 60);
			this.chartCot.Name = "chartCot";
			this.chartCot.Size = new System.Drawing.Size(925, 365);
			this.chartCot.TabIndex = 7;
			this.chartCot.Text = "chart1";
			title1.Name = "Biểu Đồ Doanh Thu Theo Ngày";
			this.chartCot.Titles.Add(title1);
			// 
			// ThongKeTheoNam
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(949, 437);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cmbNam);
			this.Controls.Add(this.btnShow);
			this.Controls.Add(this.chartCot);
			this.Name = "ThongKeTheoNam";
			this.Text = "ThongKeTheoNam";
			this.Load += new System.EventHandler(this.ThongKeTheoNam_Load);
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cmbNam;
		private System.Windows.Forms.Button btnShow;
		private System.Windows.Forms.DataVisualization.Charting.Chart chartCot;
	}
}