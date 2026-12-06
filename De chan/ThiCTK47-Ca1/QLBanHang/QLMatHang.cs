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
	public partial class QLMatHang : Form
	{
		private string connectionString = "";
		private List<MatHang> dsMatHang;

		public QLMatHang()
		{
			InitializeComponent();
			connectionString = ConfigurationManager
				.ConnectionStrings["default"].ConnectionString;
			dsMatHang = new List<MatHang>();
		}

		private void QLMatHang_Load(object sender, EventArgs e)
		{
			dgvDSMatHang.AutoGenerateColumns = false;
			rdTatCa.Checked = true;
		}

		

		private List<MatHang> LayDanhSachMatHangTheoLoai(int maLoai)
		{
			var dsMatHang = new List<MatHang>();
			var table = new DataTable();

			using (var conn = new SqlConnection(connectionString))
			using (var command = conn.CreateCommand())
			{
				command.CommandText = "SELECT mh.MaMatHang, mh.TenMatHang, mh.SoLuong, mh.DonGia, mh.MaLoai, l.TenLoai FROM MatHang mh JOIN LoaiMatHang l ON mh.MaLoai = l.MaLoai WHERE (@MaLoai = 0 OR mh.MaLoai = @MaLoai)";
				command.Parameters.Add("@MaLoai", SqlDbType.Int).Value = maLoai;

				var adapter = new SqlDataAdapter(command);

				adapter.Fill(table);
			}

			foreach (DataRow row in table.Rows)
			{
				var mh = new MatHang(row);
				dsMatHang.Add(mh);
			}

			dgvDSMatHang.DataSource = table;
			return dsMatHang;
		}

		private void btnThemMH_Click(object sender, EventArgs e)
		{
			var dlg = new MatHangForm();
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				var maLoai = dlg.MaLoaiMH;
				//cbbLoaiMH.SelectedValue = maLoai;
				LayDanhSachMatHangTheoLoai(maLoai);
			}
		}

		private void dgvDSMatHang_DoubleClick(object sender, EventArgs e)
		{
			if (dgvDSMatHang.SelectedRows.Count > 0)
			{
				var maDT = 1;
				var dlg = new MatHangForm(maDT);
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					LayDanhSachMatHangTheoLoai(0);
				}
			}
		}

		private void tsmiXoa_Click(object sender, EventArgs e)
		{
			string dsMaMH = "";
			if (dgvDSMatHang.SelectedRows.Count > 0)
			{
				using (var conn = new SqlConnection(connectionString))
				using (var command = conn.CreateCommand())
				{
					command.CommandText = "DELETE FROM MatHang WHERE MaMatHang = @MaMH";
					var p = command.Parameters.Add("@MaMH", SqlDbType.Int);
					conn.Open();

					foreach (DataGridViewRow row in dgvDSMatHang.SelectedRows)
					{
						var maMH = Convert.ToInt32(row.Cells[0].Value);

						try
						{
							p.Value = maMH;
							var num = command.ExecuteNonQuery();
							if (num > 0)
							{
								dsMaMH += maMH + ", ";
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show("Có lỗi xảy ra khi xóa mặt hàng có mã " + maMH + "\n" + ex.Message, "Thông báo");
						}
					}
				}

				if (!string.IsNullOrWhiteSpace(dsMaMH))
				{
					//LayDanhSachMatHangTheoLoai(Convert.ToInt32(cbbLoaiMH.SelectedValue));
					MessageBox.Show("Đã xóa các mặt hàng: " + dsMaMH, "Thông báo");
				}

			}
		}		

		private void rdTatCa_CheckedChanged(object sender, EventArgs e)
		{
			dsMatHang = LayDanhSachMatHangTheoLoai(0);			
		}

		private void rdBia_CheckedChanged(object sender, EventArgs e)
		{
			dsMatHang = LayDanhSachMatHangTheoLoai(1);
			
		}

		private void rdDau_CheckedChanged(object sender, EventArgs e)
		{
			dsMatHang = LayDanhSachMatHangTheoLoai(2);
			
		}

		private void rdHatnem_CheckedChanged(object sender, EventArgs e)
		{
			dsMatHang = LayDanhSachMatHangTheoLoai(3);
			
		}

		private void rdBotGiat_CheckedChanged(object sender, EventArgs e)
		{
			dsMatHang = LayDanhSachMatHangTheoLoai(4);
			
		}

		private void tsmiTongSoLuongBan_Click(object sender, EventArgs e)
		{
			if (dgvDSMatHang.SelectedRows.Count > 0)
			{
				var maMH = Convert.ToInt32(dgvDSMatHang.SelectedRows[0].Cells[0].Value);
				//var dlg = new StatisticsForm(maDT);
				//dlg.ShowDialog();

				using (var conn = new SqlConnection(connectionString))
				using (var command = conn.CreateCommand())
				{
					command.CommandType = CommandType.StoredProcedure;
					command.CommandText = "TongSoLuongDaBan";
					command.Parameters.Add("@MaMH", SqlDbType.Int).Value = maMH;

					conn.Open();
					var kq = command.ExecuteScalar();

					MessageBox.Show($"Tổng số lượng mặt hàng đã bán là {kq}", "Thông báo");
				}
			}
		}

		private void txtTimKiem_TextChanged(object sender, EventArgs e)
		{
			var chuoiTim = txtTimKiem.Text.Trim();
			var ds = new List<MatHang>();
			var kq = ds.Where(mh =>
				(rdTimTheoTen.Checked && mh.TenMatHang.IndexOf(chuoiTim, StringComparison.OrdinalIgnoreCase) >= 0)
				|| (rdTimTheoMa.Checked && mh.MaMatHang.ToString().IndexOf(chuoiTim, StringComparison.OrdinalIgnoreCase) >= 0)
				).ToList();
			
		}
	}
}
