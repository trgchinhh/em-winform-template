using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace TapLamSingleTon {
	internal class LuuVaNapSQLite {
		private static string chuoiketnoi = @"Data Source=QLNV_SINGLETON.db";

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
			return ketnoi;
		}

		public static void Luudulieu(Dictionary<string, NhanVien> Danhsachnhanvien,
									 Dictionary<string, NhanVien> Danhsachnhanvienbixoa) {
			SqliteConnection ketnoi = Ketnoi();
			try {
				string lenh = "DELETE FROM NhanVien";
				SqliteCommand lenhsqlite = new SqliteCommand(lenh, ketnoi);
				lenhsqlite.ExecuteNonQuery();
				foreach(NhanVien nv in Danhsachnhanvien.Values) {
					lenh = @"INSERT INTO NhanVien
							(Hoten, Maso, Ngaysinh, Gioitinh, Loainhanvien, Diachi, Luong, Bixoa)
							VALUES
							(@hoten, @maso, @ngaysinh, @gioitinh, @loainhanvien, @diachi, @luong, @bixoa)";
					lenhsqlite = new SqliteCommand(lenh, ketnoi);
					lenhsqlite.Parameters.AddWithValue("@hoten", nv.Hoten);
					lenhsqlite.Parameters.AddWithValue("@maso", nv.Maso);
					lenhsqlite.Parameters.AddWithValue("ngaysinh", nv.Ngaysinh);
					lenhsqlite.Parameters.AddWithValue("gioitinh", nv.Gioitinh);
					lenhsqlite.Parameters.AddWithValue("@loainhanvien", nv.Loainhanvien);
					lenhsqlite.Parameters.AddWithValue("@diachi", nv.Diachi);
					lenhsqlite.Parameters.AddWithValue("@luong", nv.Luong);
					lenhsqlite.Parameters.AddWithValue("@bixoa", false);
					lenhsqlite.ExecuteNonQuery();
				}
				foreach (NhanVien nv in Danhsachnhanvienbixoa.Values) {
					lenh = @"INSERT INTO NhanVien
							(Hoten, Maso, Ngaysinh, Gioitinh, Loainhanvien, Diachi, Luong, Bixoa)
							VALUES
							(@hoten, @maso, @ngaysinh, @gioitinh, @loainhanvien, @diachi, @luong, @bixoa)";
					lenhsqlite = new SqliteCommand(lenh, ketnoi);
					lenhsqlite.Parameters.AddWithValue("@hoten", nv.Hoten);
					lenhsqlite.Parameters.AddWithValue("@maso", nv.Maso);
					lenhsqlite.Parameters.AddWithValue("ngaysinh", nv.Ngaysinh);
					lenhsqlite.Parameters.AddWithValue("gioitinh", nv.Gioitinh);
					lenhsqlite.Parameters.AddWithValue("@loainhanvien", nv.Loainhanvien);
					lenhsqlite.Parameters.AddWithValue("@diachi", nv.Diachi);
					lenhsqlite.Parameters.AddWithValue("@luong", nv.Luong);
					lenhsqlite.Parameters.AddWithValue("@bixoa", true);
					lenhsqlite.ExecuteNonQuery();
				}
			} catch(Exception err) {
				MessageBox.Show(
					$"Lỗi: {err.Message}",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error
				);
			} finally {
				ketnoi.Close();
			}
		}

		public static void Napdulieu(Dictionary<string, NhanVien> Danhsachnhanvien,
									 Dictionary<string, NhanVien> Danhsachnhanvienbixoa) {
			SqliteConnection ketnoi = Ketnoi();
			SqliteDataReader docdulieu = null;
			try {
				string lenh = @"SELECT * FROM NhanVien";
				SqliteCommand lenhsqlite = new SqliteCommand(lenh, ketnoi);
				docdulieu = lenhsqlite.ExecuteReader();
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
					if (Convert.ToInt64(docdulieu[7].ToString()) == 1) {
						Danhsachnhanvienbixoa.Add(nv.Maso, nv);
					} else {
						Danhsachnhanvien.Add(nv.Maso, nv);
					}
				} 
			} catch(Exception err) {
				MessageBox.Show(
					$"Lỗi: {err.Message}",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error
				);
			} finally {
				docdulieu.Close();
				ketnoi.Close();
			}	
		}
	}
}
