namespace QLBanHang
{
	partial class QLMatHang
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
			this.components = new System.ComponentModel.Container();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgvDSMatHang = new System.Windows.Forms.DataGridView();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.tsmiXoa = new System.Windows.Forms.ToolStripMenuItem();
			this.tsmiTongSoLuongBan = new System.Windows.Forms.ToolStripMenuItem();
			this.xemLịchSửBánHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.label1 = new System.Windows.Forms.Label();
			this.btnThemMH = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.rdBotGiat = new System.Windows.Forms.RadioButton();
			this.rdHatnem = new System.Windows.Forms.RadioButton();
			this.rdDau = new System.Windows.Forms.RadioButton();
			this.rdBia = new System.Windows.Forms.RadioButton();
			this.rdTatCa = new System.Windows.Forms.RadioButton();
			this.rdTimTheoTen = new System.Windows.Forms.RadioButton();
			this.rdTimTheoMa = new System.Windows.Forms.RadioButton();
			this.txtTimKiem = new System.Windows.Forms.TextBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvDSMatHang)).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvDSMatHang
			// 
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvDSMatHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.dgvDSMatHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDSMatHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column6});
			this.dgvDSMatHang.ContextMenuStrip = this.contextMenuStrip1;
			this.dgvDSMatHang.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgvDSMatHang.Location = new System.Drawing.Point(12, 170);
			this.dgvDSMatHang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dgvDSMatHang.Name = "dgvDSMatHang";
			this.dgvDSMatHang.RowHeadersWidth = 51;
			this.dgvDSMatHang.RowTemplate.Height = 29;
			this.dgvDSMatHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvDSMatHang.Size = new System.Drawing.Size(802, 218);
			this.dgvDSMatHang.TabIndex = 18;
			this.dgvDSMatHang.DoubleClick += new System.EventHandler(this.dgvDSMatHang_DoubleClick);
			// 
			// Column1
			// 
			this.Column1.DataPropertyName = "MaMatHang";
			this.Column1.HeaderText = "Mã MH";
			this.Column1.MinimumWidth = 6;
			this.Column1.Name = "Column1";
			this.Column1.Width = 90;
			// 
			// Column2
			// 
			this.Column2.DataPropertyName = "TenMatHang";
			this.Column2.HeaderText = "Tên mặt hàng";
			this.Column2.MinimumWidth = 6;
			this.Column2.Name = "Column2";
			this.Column2.Width = 120;
			// 
			// Column3
			// 
			this.Column3.DataPropertyName = "SoLuong";
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.Column3.DefaultCellStyle = dataGridViewCellStyle2;
			this.Column3.HeaderText = "Số lượng";
			this.Column3.MinimumWidth = 6;
			this.Column3.Name = "Column3";
			this.Column3.Width = 90;
			// 
			// Column4
			// 
			this.Column4.DataPropertyName = "DonGia";
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
			this.Column4.DefaultCellStyle = dataGridViewCellStyle3;
			this.Column4.HeaderText = "Đơn giá";
			this.Column4.MinimumWidth = 6;
			this.Column4.Name = "Column4";
			this.Column4.Width = 90;
			// 
			// Column6
			// 
			this.Column6.DataPropertyName = "TenLoai";
			this.Column6.HeaderText = "Loại MH";
			this.Column6.MinimumWidth = 6;
			this.Column6.Name = "Column6";
			this.Column6.Width = 130;
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiXoa,
            this.tsmiTongSoLuongBan,
            this.xemLịchSửBánHàngToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(296, 76);
			// 
			// tsmiXoa
			// 
			this.tsmiXoa.Name = "tsmiXoa";
			this.tsmiXoa.Size = new System.Drawing.Size(295, 24);
			this.tsmiXoa.Text = "Xóa";
			this.tsmiXoa.Click += new System.EventHandler(this.tsmiXoa_Click);
			// 
			// tsmiTongSoLuongBan
			// 
			this.tsmiTongSoLuongBan.Name = "tsmiTongSoLuongBan";
			this.tsmiTongSoLuongBan.Size = new System.Drawing.Size(295, 24);
			this.tsmiTongSoLuongBan.Text = "Tổng số lượng mặt hàng đã bán ";
			this.tsmiTongSoLuongBan.Click += new System.EventHandler(this.tsmiTongSoLuongBan_Click);
			// 
			// xemLịchSửBánHàngToolStripMenuItem
			// 
			this.xemLịchSửBánHàngToolStripMenuItem.Name = "xemLịchSửBánHàngToolStripMenuItem";
			this.xemLịchSửBánHàngToolStripMenuItem.Size = new System.Drawing.Size(295, 24);
			this.xemLịchSửBánHàngToolStripMenuItem.Text = "Xem lịch sử bán hàng";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 139);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(129, 16);
			this.label1.TabIndex = 17;
			this.label1.Text = "Danh sách mặt hàng";
			// 
			// btnThemMH
			// 
			this.btnThemMH.Location = new System.Drawing.Point(769, 143);
			this.btnThemMH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnThemMH.Name = "btnThemMH";
			this.btnThemMH.Size = new System.Drawing.Size(35, 23);
			this.btnThemMH.TabIndex = 25;
			this.btnThemMH.Text = "+";
			this.btnThemMH.UseVisualStyleBackColor = true;
			this.btnThemMH.Click += new System.EventHandler(this.btnThemMH_Click);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.groupBox3);
			this.groupBox1.Controls.Add(this.rdBotGiat);
			this.groupBox1.Controls.Add(this.rdHatnem);
			this.groupBox1.Controls.Add(this.rdDau);
			this.groupBox1.Controls.Add(this.rdBia);
			this.groupBox1.Controls.Add(this.rdTatCa);
			this.groupBox1.Location = new System.Drawing.Point(65, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(587, 48);
			this.groupBox1.TabIndex = 28;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Chọn loại mặt hàng";
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.textBox2);
			this.groupBox3.Controls.Add(this.radioButton3);
			this.groupBox3.Controls.Add(this.radioButton4);
			this.groupBox3.Location = new System.Drawing.Point(113, 47);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(523, 61);
			this.groupBox3.TabIndex = 29;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Tìm kiếm";
			// 
			// textBox2
			// 
			this.textBox2.Location = new System.Drawing.Point(232, 21);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(266, 22);
			this.textBox2.TabIndex = 29;
			// 
			// radioButton3
			// 
			this.radioButton3.AutoSize = true;
			this.radioButton3.Location = new System.Drawing.Point(132, 23);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(82, 20);
			this.radioButton3.TabIndex = 28;
			this.radioButton3.Text = "Theo mã";
			this.radioButton3.UseVisualStyleBackColor = true;
			// 
			// radioButton4
			// 
			this.radioButton4.AutoSize = true;
			this.radioButton4.Checked = true;
			this.radioButton4.Location = new System.Drawing.Point(21, 23);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(81, 20);
			this.radioButton4.TabIndex = 28;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "Theo tên";
			this.radioButton4.UseVisualStyleBackColor = true;
			// 
			// rdBotGiat
			// 
			this.rdBotGiat.AutoSize = true;
			this.rdBotGiat.Location = new System.Drawing.Point(479, 22);
			this.rdBotGiat.Name = "rdBotGiat";
			this.rdBotGiat.Size = new System.Drawing.Size(73, 20);
			this.rdBotGiat.TabIndex = 0;
			this.rdBotGiat.Text = "Bột giặt";
			this.rdBotGiat.UseVisualStyleBackColor = true;
			this.rdBotGiat.CheckedChanged += new System.EventHandler(this.rdBotGiat_CheckedChanged);
			// 
			// rdHatnem
			// 
			this.rdHatnem.AutoSize = true;
			this.rdHatnem.Location = new System.Drawing.Point(376, 21);
			this.rdHatnem.Name = "rdHatnem";
			this.rdHatnem.Size = new System.Drawing.Size(78, 20);
			this.rdHatnem.TabIndex = 0;
			this.rdHatnem.Text = "Hạt nêm";
			this.rdHatnem.UseVisualStyleBackColor = true;
			this.rdHatnem.CheckedChanged += new System.EventHandler(this.rdHatnem_CheckedChanged);
			// 
			// rdDau
			// 
			this.rdDau.AutoSize = true;
			this.rdDau.Location = new System.Drawing.Point(273, 21);
			this.rdDau.Name = "rdDau";
			this.rdDau.Size = new System.Drawing.Size(71, 20);
			this.rdDau.TabIndex = 0;
			this.rdDau.Text = "Dầu ăn";
			this.rdDau.UseVisualStyleBackColor = true;
			this.rdDau.CheckedChanged += new System.EventHandler(this.rdDau_CheckedChanged);
			// 
			// rdBia
			// 
			this.rdBia.AutoSize = true;
			this.rdBia.Location = new System.Drawing.Point(134, 22);
			this.rdBia.Name = "rdBia";
			this.rdBia.Size = new System.Drawing.Size(119, 20);
			this.rdBia.TabIndex = 0;
			this.rdBia.Text = "Bia - Nước ngọt";
			this.rdBia.UseVisualStyleBackColor = true;
			this.rdBia.CheckedChanged += new System.EventHandler(this.rdBia_CheckedChanged);
			// 
			// rdTatCa
			// 
			this.rdTatCa.AutoSize = true;
			this.rdTatCa.Location = new System.Drawing.Point(37, 22);
			this.rdTatCa.Name = "rdTatCa";
			this.rdTatCa.Size = new System.Drawing.Size(66, 20);
			this.rdTatCa.TabIndex = 0;
			this.rdTatCa.Text = "Tất cả";
			this.rdTatCa.UseVisualStyleBackColor = true;
			this.rdTatCa.CheckedChanged += new System.EventHandler(this.rdTatCa_CheckedChanged);
			// 
			// rdTimTheoTen
			// 
			this.rdTimTheoTen.AutoSize = true;
			this.rdTimTheoTen.Checked = true;
			this.rdTimTheoTen.Location = new System.Drawing.Point(21, 23);
			this.rdTimTheoTen.Name = "rdTimTheoTen";
			this.rdTimTheoTen.Size = new System.Drawing.Size(81, 20);
			this.rdTimTheoTen.TabIndex = 28;
			this.rdTimTheoTen.TabStop = true;
			this.rdTimTheoTen.Text = "Theo tên";
			this.rdTimTheoTen.UseVisualStyleBackColor = true;
			// 
			// rdTimTheoMa
			// 
			this.rdTimTheoMa.AutoSize = true;
			this.rdTimTheoMa.Location = new System.Drawing.Point(132, 23);
			this.rdTimTheoMa.Name = "rdTimTheoMa";
			this.rdTimTheoMa.Size = new System.Drawing.Size(82, 20);
			this.rdTimTheoMa.TabIndex = 28;
			this.rdTimTheoMa.Text = "Theo mã";
			this.rdTimTheoMa.UseVisualStyleBackColor = true;
			// 
			// txtTimKiem
			// 
			this.txtTimKiem.Location = new System.Drawing.Point(232, 21);
			this.txtTimKiem.Name = "txtTimKiem";
			this.txtTimKiem.Size = new System.Drawing.Size(266, 22);
			this.txtTimKiem.TabIndex = 29;
			this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.txtTimKiem);
			this.groupBox2.Controls.Add(this.rdTimTheoMa);
			this.groupBox2.Controls.Add(this.rdTimTheoTen);
			this.groupBox2.Location = new System.Drawing.Point(94, 75);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(523, 61);
			this.groupBox2.TabIndex = 27;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Tìm kiếm";
			// 
			// QLMatHang
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(825, 435);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.btnThemMH);
			this.Controls.Add(this.dgvDSMatHang);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "QLMatHang";
			this.Text = "Quản lý mặt hàng";
			this.Load += new System.EventHandler(this.QLMatHang_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvDSMatHang)).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvDSMatHang;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnThemMH;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.ToolStripMenuItem tsmiXoa;
		private System.Windows.Forms.ToolStripMenuItem tsmiTongSoLuongBan;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.RadioButton rdBotGiat;
		private System.Windows.Forms.RadioButton rdHatnem;
		private System.Windows.Forms.RadioButton rdDau;
		private System.Windows.Forms.RadioButton rdBia;
		private System.Windows.Forms.RadioButton rdTatCa;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
		private System.Windows.Forms.GroupBox groupBox3;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.RadioButton radioButton3;
		private System.Windows.Forms.RadioButton radioButton4;
		private System.Windows.Forms.RadioButton rdTimTheoTen;
		private System.Windows.Forms.RadioButton rdTimTheoMa;
		private System.Windows.Forms.TextBox txtTimKiem;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.ToolStripMenuItem xemLịchSửBánHàngToolStripMenuItem;
	}
}