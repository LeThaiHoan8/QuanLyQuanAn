namespace APP_QLBAN_DIEM_TAM_SANG.folder_thong_ke
{
	partial class ThongKeSanPhamBanChay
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
			this.chartCot = new System.Windows.Forms.DataVisualization.Charting.Chart();
			this.btnShow = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.dtpNgayBD = new System.Windows.Forms.DateTimePicker();
			this.dtpNgayKT = new System.Windows.Forms.DateTimePicker();
			this.label4 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.cmbTopSP = new System.Windows.Forms.ComboBox();
			this.chkTimNgay = new System.Windows.Forms.CheckBox();
			this.chkTimSP = new System.Windows.Forms.CheckBox();
			this.pnTimNgay = new System.Windows.Forms.Panel();
			this.pnTimSP = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).BeginInit();
			this.pnTimNgay.SuspendLayout();
			this.pnTimSP.SuspendLayout();
			this.SuspendLayout();
			// 
			// chartCot
			// 
			chartArea1.Name = "ChartArea1";
			this.chartCot.ChartAreas.Add(chartArea1);
			legend1.Name = "Legend1";
			this.chartCot.Legends.Add(legend1);
			this.chartCot.Location = new System.Drawing.Point(70, 188);
			this.chartCot.Name = "chartCot";
			series1.ChartArea = "ChartArea1";
			series1.Legend = "Legend1";
			series1.Name = "Series1";
			this.chartCot.Series.Add(series1);
			this.chartCot.Size = new System.Drawing.Size(701, 258);
			this.chartCot.TabIndex = 0;
			this.chartCot.Text = "chart1";
			// 
			// btnShow
			// 
			this.btnShow.Location = new System.Drawing.Point(122, 25);
			this.btnShow.Name = "btnShow";
			this.btnShow.Size = new System.Drawing.Size(75, 23);
			this.btnShow.TabIndex = 7;
			this.btnShow.Text = "Hiển thị";
			this.btnShow.UseVisualStyleBackColor = true;
			this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(329, 17);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(55, 13);
			this.label3.TabIndex = 57;
			this.label3.Text = "Đến Ngày";
			// 
			// dtpNgayBD
			// 
			this.dtpNgayBD.CustomFormat = "MM/dd/yyyy";
			this.dtpNgayBD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayBD.Location = new System.Drawing.Point(188, 14);
			this.dtpNgayBD.Name = "dtpNgayBD";
			this.dtpNgayBD.Size = new System.Drawing.Size(100, 20);
			this.dtpNgayBD.TabIndex = 58;
			// 
			// dtpNgayKT
			// 
			this.dtpNgayKT.CustomFormat = "MM/dd/yyyy";
			this.dtpNgayKT.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayKT.Location = new System.Drawing.Point(398, 12);
			this.dtpNgayKT.Name = "dtpNgayKT";
			this.dtpNgayKT.Size = new System.Drawing.Size(100, 20);
			this.dtpNgayKT.TabIndex = 60;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(122, 17);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(48, 13);
			this.label4.TabIndex = 59;
			this.label4.Text = "Từ Ngày";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(150, 18);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(127, 13);
			this.label1.TabIndex = 62;
			this.label1.Text = "Top Sản Phẩm Bán Chạy";
			// 
			// cmbTopSP
			// 
			this.cmbTopSP.FormattingEnabled = true;
			this.cmbTopSP.Items.AddRange(new object[] {
            "5",
            "10",
            "15",
            "20",
            "30",
            "50",
            "70",
            "100"});
			this.cmbTopSP.Location = new System.Drawing.Point(283, 10);
			this.cmbTopSP.Name = "cmbTopSP";
			this.cmbTopSP.Size = new System.Drawing.Size(121, 21);
			this.cmbTopSP.TabIndex = 61;
			// 
			// chkTimNgay
			// 
			this.chkTimNgay.AutoSize = true;
			this.chkTimNgay.Location = new System.Drawing.Point(6, 19);
			this.chkTimNgay.Name = "chkTimNgay";
			this.chkTimNgay.Size = new System.Drawing.Size(93, 17);
			this.chkTimNgay.TabIndex = 63;
			this.chkTimNgay.Text = "Tìm theo ngày";
			this.chkTimNgay.UseVisualStyleBackColor = true;
			this.chkTimNgay.CheckedChanged += new System.EventHandler(this.chkTimNgay_CheckedChanged);
			// 
			// chkTimSP
			// 
			this.chkTimSP.AutoSize = true;
			this.chkTimSP.Location = new System.Drawing.Point(6, 14);
			this.chkTimSP.Name = "chkTimSP";
			this.chkTimSP.Size = new System.Drawing.Size(116, 17);
			this.chkTimSP.TabIndex = 64;
			this.chkTimSP.Text = "Tìm theo sản phẩm";
			this.chkTimSP.UseVisualStyleBackColor = true;
			this.chkTimSP.CheckedChanged += new System.EventHandler(this.chkTimSP_CheckedChanged);
			// 
			// pnTimNgay
			// 
			this.pnTimNgay.Controls.Add(this.chkTimNgay);
			this.pnTimNgay.Controls.Add(this.label3);
			this.pnTimNgay.Controls.Add(this.label4);
			this.pnTimNgay.Controls.Add(this.dtpNgayBD);
			this.pnTimNgay.Controls.Add(this.dtpNgayKT);
			this.pnTimNgay.Location = new System.Drawing.Point(235, 25);
			this.pnTimNgay.Name = "pnTimNgay";
			this.pnTimNgay.Size = new System.Drawing.Size(536, 48);
			this.pnTimNgay.TabIndex = 67;
			// 
			// pnTimSP
			// 
			this.pnTimSP.Controls.Add(this.chkTimSP);
			this.pnTimSP.Controls.Add(this.label1);
			this.pnTimSP.Controls.Add(this.cmbTopSP);
			this.pnTimSP.Location = new System.Drawing.Point(235, 90);
			this.pnTimSP.Name = "pnTimSP";
			this.pnTimSP.Size = new System.Drawing.Size(536, 47);
			this.pnTimSP.TabIndex = 68;
			// 
			// ThongKeSanPhamBanChay
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.pnTimSP);
			this.Controls.Add(this.pnTimNgay);
			this.Controls.Add(this.btnShow);
			this.Controls.Add(this.chartCot);
			this.Name = "ThongKeSanPhamBanChay";
			this.Text = "ThongKeSanPhamBanChay";
			this.Load += new System.EventHandler(this.ThongKeSanPhamBanChay_Load);
			((System.ComponentModel.ISupportInitialize)(this.chartCot)).EndInit();
			this.pnTimNgay.ResumeLayout(false);
			this.pnTimNgay.PerformLayout();
			this.pnTimSP.ResumeLayout(false);
			this.pnTimSP.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataVisualization.Charting.Chart chartCot;
		private System.Windows.Forms.Button btnShow;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.DateTimePicker dtpNgayBD;
		private System.Windows.Forms.DateTimePicker dtpNgayKT;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cmbTopSP;
		private System.Windows.Forms.CheckBox chkTimNgay;
		private System.Windows.Forms.CheckBox chkTimSP;
		private System.Windows.Forms.Panel pnTimNgay;
		private System.Windows.Forms.Panel pnTimSP;
	}
}