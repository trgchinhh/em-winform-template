using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TapLamSingleTon {
	internal class LuuVaNapSQL {
		private static string chuoiketnoi = @"Data Source=DESKTOP-E85EMI4\SQLEXPRESS;
											Initial Catalog=QLNV_SINGLETON;
											Integrated Security=True;
											Persist Security Info=False;
											Pooling=False;
											MultipleActiveResultSets=False;
											Encrypt=True;
											TrustServerCertificate=True";

		public static SqlConnection Kiemtraketnoi() {
			SqlConnection ketnoi = new SqlConnection(chuoiketnoi);
			ketnoi.Open();
			return ketnoi;
		}

		public static void Luudulieu(Dictionary<string, NhanVien> Danhsachnhanvien,
									 Dictionary<string, NhanVien> Danhsachnhanvienbixoa) {
			SqlConnection ketnoi = Kiemtraketnoi();
			try {
				string lenh = "DELETE FROM NhanVien";
				SqlCommand lenhsql = new SqlCommand(lenh, ketnoi);
				lenhsql.ExecuteNonQuery();
				foreach (NhanVien nv in Danhsachnhanvien.Values) {
					lenh = @"INSERT INTO NhanVien
						(Hoten, Maso, Ngaysinh, Gioitinh, Loai, Diachi, Luong, Bixoa)
						VALUES
						(@hoten, @maso, @ngaysinh, @gioitinh, @loai, @diachi, @luong, @bixoa)";
					lenhsql = new SqlCommand(lenh, ketnoi);
					lenhsql.Parameters.AddWithValue("@hoten", nv.Hoten);
					lenhsql.Parameters.AddWithValue("@maso", nv.Maso);
					lenhsql.Parameters.AddWithValue("@ngaysinh", nv.Ngaysinh);
					lenhsql.Parameters.AddWithValue("@gioitinh", nv.Gioitinh);
					lenhsql.Parameters.AddWithValue("@loai", nv.Loainhanvien);
					lenhsql.Parameters.AddWithValue("@diachi", nv.Diachi);
					lenhsql.Parameters.AddWithValue("@luong", nv.Luong);
					lenhsql.Parameters.AddWithValue("@bixoa", false);
					lenhsql.ExecuteNonQuery();
				}
				foreach (NhanVien nv in Danhsachnhanvienbixoa.Values) {
					lenh = @"INSERT INTO NhanVien
						(Hoten, Maso, Ngaysinh, Gioitinh, Loai, Diachi, Luong, Bixoa)
						VALUES
						(@hoten, @maso, @ngaysinh, @gioitinh, @loai, @diachi, @luong, @bixoa)";
					lenhsql = new SqlCommand(lenh, ketnoi);
					lenhsql.Parameters.AddWithValue("@hoten", nv.Hoten);
					lenhsql.Parameters.AddWithValue("@maso", nv.Maso);
					lenhsql.Parameters.AddWithValue("@ngaysinh", nv.Ngaysinh);
					lenhsql.Parameters.AddWithValue("@gioitinh", nv.Gioitinh);
					lenhsql.Parameters.AddWithValue("@loai", nv.Loainhanvien);
					lenhsql.Parameters.AddWithValue("@diachi", nv.Diachi);
					lenhsql.Parameters.AddWithValue("@luong", nv.Luong);
					lenhsql.Parameters.AddWithValue("@bixoa", true);
					lenhsql.ExecuteNonQuery();
				}
			} catch (Exception err) {
				MessageBox.Show(
					$"Lỗi: {err.Message}",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error
				);
			}
			finally {
				ketnoi.Close();
			}
		}

		public static void Napdulieu(Dictionary<string, NhanVien> Danhsachnhanvien,
									 Dictionary<string, NhanVien> Danhsachnhanvienbixoa) {
			SqlConnection ketnoi = Kiemtraketnoi();
			SqlDataReader docdulieu = null;
			try {
				string lenh = "SELECT * FROM NhanVien";
				SqlCommand lenhsql = new SqlCommand(lenh, ketnoi);
				docdulieu = lenhsql.ExecuteReader();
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
					if (Convert.ToBoolean(docdulieu[7].ToString())) {
						Danhsachnhanvienbixoa.Add(nv.Maso, nv);
					}
					else {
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
			}
			finally {
				docdulieu.Close();
				ketnoi.Close();
			}
		}
	}
}
