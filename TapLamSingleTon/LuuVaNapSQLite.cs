using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;

namespace TapLamSingleTon {
	internal class LuuVaNapSQLite {
		private static string duongdan = System.IO.Path.Combine(AppContext.BaseDirectory, "QLNV_SINGLETON.db");
		private static string chuoiketnoi = $"Data Source={duongdan}";

		private static SqliteConnection Ketnoi() {
			SqliteConnection ketnoi = new SqliteConnection(chuoiketnoi);
			ketnoi.Open();
			string lenh = @"
				CREATE TABLE IF NOT EXISTS NhanVien (
					Hoten			TEXT,
					Maso			TEXT PRIMARY KEY,
					Ngaysinh		TEXT,
					Gioitinh		TEXT,
					Loainhanvien	TEXT,
					Diachi			TEXT,
					Luong			REAL,
					Bixoa			INTERGER
				)";
			SqliteCommand lenhsqlite = new SqliteCommand(lenh, ketnoi);
			lenhsqlite.ExecuteNonQuery();
			lenh = "SELECT COUNT(*) FROM NhanVien";
			lenhsqlite = new SqliteCommand(lenh, ketnoi);
			if(Convert.ToInt64(lenhsqlite.ExecuteScalar()) <= 1) {
				lenh = @"
				INSERT INTO NhanVien
				(Hoten, Maso, Ngaysinh, Gioitinh, Loainhanvien, Diachi, Luong, Bixoa)
				VALUES
				('Nguyễn Văn An',    'NV001', '1995-03-12', 'Nam', 'Văn phòng',  'TP.HCM',     12000000, 0),
				('Trần Thị Bình',    'NV002', '1998-07-25', 'Nữ',  'Văn phòng',  'Đà Nẵng',    11000000, 0),
				('Lê Hoàng Cường',   'NV003', '1992-11-02', 'Nam', 'Sản xuất',   'Hà Nội',     15000000, 0),
				('Phạm Thị Dung',    'NV004', '2000-01-18', 'Nữ',  'Sản xuất',   'Cần Thơ',     7000000, 0),
				('Hoàng Minh Đức',   'NV005', '1996-05-30', 'Nam', 'Kinh doanh', 'Bình Dương', 13000000, 0),
				('Võ Thị Hà',        'NV006', '1999-09-09', 'Nữ',  'Kinh doanh', 'Long An',    10500000, 0),
				('Đặng Quốc Huy',    'NV007', '1994-12-21', 'Nam', 'Sản xuất',   'Đồng Nai',   14000000, 0),
				('Bùi Thị Hương',    'NV008', '2001-04-15', 'Nữ',  'Văn phòng',  'TP.HCM',      6500000, 0),
				('Đỗ Văn Khánh',     'NV009', '1990-08-08', 'Nam', 'Kinh doanh', 'Hải Phòng',  18000000, 0),
				('Ngô Thị Lan',      'NV010', '1997-02-27', 'Nữ',  'Văn phòng',  'Huế',        11500000, 0),
				('Dương Gia Long',   'NV011', '1993-06-14', 'Nam', 'Sản xuất',   'Vũng Tàu',   16000000, 0),
				('Lý Thị Mai',       'NV012', '2002-10-03', 'Nữ',  'Sản xuất',   'Tiền Giang',  6000000, 0),
				('Trịnh Công Nam',   'NV013', '1991-03-19', 'Nam', 'Kinh doanh', 'Quảng Nam',  17000000, 0),
				('Mai Thị Ngọc',     'NV014', '1998-12-05', 'Nữ',  'Văn phòng',  'Bến Tre',    10000000, 0),
				('Phan Tấn Phát',    'NV015', '1995-07-07', 'Nam', 'Kinh doanh', 'TP.HCM',     12500000, 0),
				('Hồ Thị Quỳnh',     'NV016', '2000-05-22', 'Nữ',  'Sản xuất',   'An Giang',    7500000, 0),
				('Vũ Đình Sơn',      'NV017', '1989-01-11', 'Nam', 'Sản xuất',   'Nghệ An',    20000000, 0),
				('Tô Thị Thảo',      'NV018', '1996-09-28', 'Nữ',  'Văn phòng',  'Tây Ninh',   11800000, 0),
				('Châu Anh Tuấn',    'NV019', '1999-11-16', 'Nam', 'Kinh doanh', 'Kiên Giang',  8000000, 0),
				('Đinh Thị Yến',     'NV020', '1994-04-04', 'Nữ',  'Kinh doanh', 'Khánh Hòa',  13500000, 0)";
				lenhsqlite = new SqliteCommand(lenh, ketnoi);
				lenhsqlite.ExecuteNonQuery();
			}
			return ketnoi;
		}

		private static void Hienthiloi(string loi) {
			MessageBox.Show(
				$"Lỗi: {loi}",
				"Thông báo",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error
			);
		}

		public static bool Them(NhanVien nv) {
			SqliteConnection ketnoi = Ketnoi();
			try {
				string lenh = @"INSERT INTO NhanVien
								(Hoten, Maso, Ngaysinh, Gioitinh, Loainhanvien, Diachi, Luong, Bixoa)
								VALUES
								(@hoten, @maso, @ngaysinh, @gioitinh, @loainhanvien, @diachi, @luong, @bixoa)";
				SqliteCommand lenhsql = new SqliteCommand(lenh, ketnoi);
				lenhsql.Parameters.AddWithValue("@hoten", nv.Hoten);
				lenhsql.Parameters.AddWithValue("@maso", nv.Maso);
				lenhsql.Parameters.AddWithValue("@ngaysinh", nv.Ngaysinh);
				lenhsql.Parameters.AddWithValue("@gioitinh", nv.Gioitinh);
				lenhsql.Parameters.AddWithValue("@loainhanvien", nv.Loainhanvien);
				lenhsql.Parameters.AddWithValue("@diachi", nv.Diachi);
				lenhsql.Parameters.AddWithValue("@luong", nv.Luong);
				lenhsql.Parameters.AddWithValue("@bixoa", 0);
				return lenhsql.ExecuteNonQuery() > 0;
			} catch(Exception err) {
				Hienthiloi(err.Message);
				return false;
			} finally {
				ketnoi.Close();
			}
		}

		public static bool Xoa(string maso) {
			SqliteConnection ketnoi = Ketnoi();
			try {
				string lenh = @"UPDATE NhanVien SET Bixoa = 1
								WHERE Maso = @maso";
				SqliteCommand lenhsql = new SqliteCommand(lenh, ketnoi);
				lenhsql.Parameters.AddWithValue("@maso", maso);
				return lenhsql.ExecuteNonQuery() > 0;
			} catch(Exception err) {
				Hienthiloi(err.Message);
				return false;
			} finally {
				ketnoi.Close();
			}
		}

		public static bool Sua(NhanVien nvmoi) {
			SqliteConnection ketnoi = Ketnoi();
			try {
				string lenh = @"UPDATE NhanVien SET 
							Hoten=@hoten, 
							Ngaysinh=@ngaysinh, 
							Gioitinh=@gioitinh, 
							Loainhanvien=@loainhanvien, 
							Diachi=@diachi,
							Luong=@luong
							WHERE Maso=@maso";
				SqliteCommand lenhsql = new SqliteCommand(lenh, ketnoi);
				lenhsql.Parameters.AddWithValue("@hoten", nvmoi.Hoten);
				lenhsql.Parameters.AddWithValue("@maso", nvmoi.Maso);
				lenhsql.Parameters.AddWithValue("@ngaysinh", nvmoi.Ngaysinh);
				lenhsql.Parameters.AddWithValue("@gioitinh", nvmoi.Gioitinh);
				lenhsql.Parameters.AddWithValue("@loainhanvien", nvmoi.Loainhanvien);
				lenhsql.Parameters.AddWithValue("@diachi", nvmoi.Diachi);
				lenhsql.Parameters.AddWithValue("@luong", nvmoi.Luong);
				return lenhsql.ExecuteNonQuery() > 0;
			} catch(Exception err) {
				Hienthiloi(err.Message);
				return false;
			} finally {
				ketnoi.Close();
			}
		}

		public static Dictionary<string, NhanVien> Timkiem(string maso) {
			SqliteConnection ketnoi = Ketnoi();
			SqliteDataReader docdulieu = null;
			try {
				Dictionary<string, NhanVien> danhsachcantim = new();
				string lenh = @"SELECT * FROM NhanVien
								WHERE Maso=@maso";
				SqliteCommand lenhsql = new SqliteCommand(lenh, ketnoi);
				lenhsql.Parameters.AddWithValue("@maso", maso);
				docdulieu = lenhsql.ExecuteReader();
				while (docdulieu.Read()) {
					if(Convert.ToInt64(docdulieu[7]) == 1) {
						break;
					}
					NhanVien nv = new NhanVien(
						docdulieu[0].ToString(),
						docdulieu[1].ToString(),
						Convert.ToDateTime(docdulieu[2].ToString()),
						docdulieu[3].ToString(),
						docdulieu[4].ToString(),
						docdulieu[5].ToString(),
						Convert.ToDouble(docdulieu[6].ToString())
					);	
					danhsachcantim.Add(nv.Maso, nv);
				}
				return danhsachcantim;
			} catch(Exception err) {
				Hienthiloi(err.Message);
				return null;
			} finally {
				ketnoi.Close();
			}
		}

		public static bool Khoiphuc(string maso) {
			SqliteConnection ketnoi = Ketnoi();
			try {
				string lenh = @"UPDATE NhanVien SET Bixoa=0
								WHERE Maso=@maso";
				SqliteCommand lenhsql = new SqliteCommand(lenh, ketnoi);
				lenhsql.Parameters.AddWithValue("@maso", maso);
				return lenhsql.ExecuteNonQuery() > 0;
			} catch(Exception err) {
				Hienthiloi(err.Message);
				return false;
			} finally {
				ketnoi.Close();
			}
		}

		public static bool Napdulieu(Dictionary<string, NhanVien> Danhsachnhanvien,
									Dictionary<string, NhanVien> Danhsachnhanvienbixoa) {
			SqliteConnection ketnoi = Ketnoi();
			SqliteDataReader docdulieu = null;
			try {
				string lenh = "SELECT * FROM NhanVien";
				SqliteCommand lenhsql = new SqliteCommand(lenh, ketnoi);
				docdulieu = lenhsql.ExecuteReader();
				Danhsachnhanvien.Clear();
				Danhsachnhanvienbixoa.Clear();
				while (docdulieu.Read()) {
					NhanVien nv = new NhanVien(
						docdulieu[0].ToString(),
						docdulieu[1].ToString(),
						Convert.ToDateTime(docdulieu[2].ToString()),
						docdulieu[3].ToString(),
						docdulieu[4].ToString(),
						docdulieu[5].ToString(),
						Convert.ToDouble(docdulieu[6].ToString())
					);
					if(Convert.ToInt64(docdulieu[7].ToString()) == 0) {
						Danhsachnhanvien.Add(nv.Maso, nv);
					} else {
						Danhsachnhanvienbixoa.Add(nv.Maso, nv);
					}
				}
				return true;
			} catch(Exception err) {
				Hienthiloi(err.Message);
				return false;
			} finally {
				docdulieu.Close();
				ketnoi.Close();
			}
		}
	}
}
