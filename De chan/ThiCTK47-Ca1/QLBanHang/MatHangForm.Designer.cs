
namespace QLBanHang
{
    partial class MatHangForm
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtMaMH = new System.Windows.Forms.TextBox();
			this.txtTenMH = new System.Windows.Forms.TextBox();
			this.cbbLoaiMH = new System.Windows.Forms.ComboBox();
			this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
			this.btnLuu = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.nudDonGia = new System.Windows.Forms.NumericUpDown();
			((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(26, 16);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(84, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã mặt hàng";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(26, 49);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(89, 16);
			this.label2.TabIndex = 0;
			this.label2.Text = "Tên mặt hàng";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(26, 124);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(60, 16);
			this.label4.TabIndex = 0;
			this.label4.Text = "Số lượng";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(26, 87);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(91, 16);
			this.label6.TabIndex = 0;
			this.label6.Text = "Loại mặt hàng";
			// 
			// txtMaMH
			// 
			this.txtMaMH.Location = new System.Drawing.Point(142, 10);
			this.txtMaMH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtMaMH.Name = "txtMaMH";
			this.txtMaMH.ReadOnly = true;
			this.txtMaMH.Size = new System.Drawing.Size(252, 22);
			this.txtMaMH.TabIndex = 0;
			this.txtMaMH.Text = "0";
			// 
			// txtTenMH
			// 
			this.txtTenMH.Location = new System.Drawing.Point(142, 43);
			this.txtTenMH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtTenMH.Name = "txtTenMH";
			this.txtTenMH.Size = new System.Drawing.Size(252, 22);
			this.txtTenMH.TabIndex = 1;
			// 
			// cbbLoaiMH
			// 
			this.cbbLoaiMH.FormattingEnabled = true;
			this.cbbLoaiMH.Location = new System.Drawing.Point(142, 80);
			this.cbbLoaiMH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.cbbLoaiMH.Name = "cbbLoaiMH";
			this.cbbLoaiMH.Size = new System.Drawing.Size(252, 24);
			this.cbbLoaiMH.TabIndex = 5;
			// 
			// nudSoLuong
			// 
			this.nudSoLuong.Location = new System.Drawing.Point(142, 119);
			this.nudSoLuong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.nudSoLuong.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
			this.nudSoLuong.Name = "nudSoLuong";
			this.nudSoLuong.Size = new System.Drawing.Size(252, 22);
			this.nudSoLuong.TabIndex = 4;
			// 
			// btnLuu
			// 
			this.btnLuu.Location = new System.Drawing.Point(170, 205);
			this.btnLuu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnLuu.Name = "btnLuu";
			this.btnLuu.Size = new System.Drawing.Size(94, 23);
			this.btnLuu.TabIndex = 11;
			this.btnLuu.Text = "Lưu";
			this.btnLuu.UseVisualStyleBackColor = true;
			this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(26, 160);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(53, 16);
			this.label3.TabIndex = 0;
			this.label3.Text = "Đơn giá";
			// 
			// nudDonGia
			// 
			this.nudDonGia.Location = new System.Drawing.Point(142, 155);
			this.nudDonGia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.nudDonGia.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
			this.nudDonGia.Name = "nudDonGia";
			this.nudDonGia.Size = new System.Drawing.Size(252, 22);
			this.nudDonGia.TabIndex = 4;
			// 
			// MatHangForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(428, 239);
			this.Controls.Add(this.btnLuu);
			this.Controls.Add(this.nudDonGia);
			this.Controls.Add(this.nudSoLuong);
			this.Controls.Add(this.cbbLoaiMH);
			this.Controls.Add(this.txtTenMH);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtMaMH);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "MatHangForm";
			this.Text = "Mặt hàng";
			this.Load += new System.EventHandler(this.MatHangForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.nudDonGia)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMaMH;
        private System.Windows.Forms.TextBox txtTenMH;
        private System.Windows.Forms.ComboBox cbbLoaiMH;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Button btnLuu;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.NumericUpDown nudDonGia;
	}
}