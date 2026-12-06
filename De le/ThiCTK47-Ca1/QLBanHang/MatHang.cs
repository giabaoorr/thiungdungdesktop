using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLBanHang
{
	public class MatHang
	{
		public int MaMatHang { get; set; }

		public string TenMatHang { get; set; }

		public int SoLuong { get; set; }

		public int DonGia { get; set; }

		public int MaLoai { get; set; }

		public string TenLoai { get; set; }

		public MatHang(DataRow row)
		{
			MaMatHang = (int)row["MaMatHang"];
			TenMatHang = row["TenMatHang"].ToString();
			SoLuong = (int)row["SoLuong"];
			DonGia = (int)row["DonGia"];
			MaLoai = (int)row["MaLoai"];
			TenLoai = row["TenLoai"].ToString();
		}
	}
}
