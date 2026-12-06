using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanHang
{
    public partial class MatHangForm : Form
    {
	    public int MaLoaiMH = 0;
	    private int _maMH;
		private string connectionString = ""; 
        public MatHangForm(int maMH=0)
        {
	        _maMH = maMH;
			InitializeComponent();
			connectionString = ConfigurationManager
				.ConnectionStrings["default"].ConnectionString;
		}

        private void MatHangForm_Load(object sender, EventArgs e)
        {
	        HienThiLoaiMatHang();
			if(_maMH > 0)
				LayMatHangTheoMa(_maMH);

        }

       
       private void HienThiLoaiMatHang()
        {
            
            var conn = new SqlConnection(connectionString);
            var command = conn.CreateCommand();
            command.CommandText = "SELECT * FROM LoaiMatHang";

            DataTable table = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(command);

            conn.Open();
            adapter.Fill(table);

            conn.Close();

            cbbLoaiMH.DataSource  = table;
            cbbLoaiMH.DisplayMember = "TenLoai";
            cbbLoaiMH.ValueMember = "MaLoai";
        }

		private void LayMatHangTheoMa(int ma)
		{
			var conn = new SqlConnection(connectionString);
			var command = conn.CreateCommand();
			command.CommandText = "SELECT * FROM MatHang WHERE MaMatHang = " + ma;

			conn.Open();
			var reader = command.ExecuteReader();

			while (reader.Read())
			{
				txtMaMH.Text = reader["MaMatHang"].ToString();
				txtTenMH.Text = reader["TenMatHang"].ToString();
				nudSoLuong.Text = reader["SoLuong"].ToString();
				nudDonGia.Text = reader["DonGia"].ToString();
				cbbLoaiMH.SelectedValue = Convert.ToInt32(reader["MaLoai"]);
			}
			conn.Close();
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			var ma = int.Parse(txtMaMH.Text);
			var ten = txtTenMH.Text;
			var soLuong = Convert.ToInt32(nudSoLuong.Value);
			var donGia = Convert.ToInt32(nudDonGia.Value);
			var loaiMH = Convert.ToInt32(cbbLoaiMH.SelectedValue);

			if (string.IsNullOrWhiteSpace(ten))
			{
				MessageBox.Show("Cần điền đầy đủ thông tin", "Thông báo");
				return;
			}

			var conn = new SqlConnection(connectionString);
			var command = conn.CreateCommand();

			//INSERT [dbo].[MonAn]
			//VALUES (N'Gỏi thập cẩm', N'Dĩa', 120000, 1)

			command.CommandText = "INSERT MatHang VALUES(@TenMH, @SoLuong, @DonGia, @MaLoai)";

			command.Parameters.AddWithValue("@TenMH", ten);
			command.Parameters.AddWithValue("@MaLoai", loaiMH);
			command.Parameters.AddWithValue("@SoLuong", soLuong);
			command.Parameters.AddWithValue("@DonGia", donGia);
			command.Parameters.AddWithValue("@MaMH", ma);

			conn.Open();
			var soDong = command.ExecuteNonQuery();
			if (soDong > 0)
			{
				MessageBox.Show("Thành công", "Thông báo");
				MaLoaiMH = loaiMH;
				DialogResult = DialogResult.OK;
			}
			else
			{
				MessageBox.Show("Có lỗi", "Thông báo");
			}
			conn.Close();
		}
	}
}
