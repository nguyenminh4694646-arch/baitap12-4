using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "SELECT TOP 1 * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = 0";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = (int)r["MaHD"],
                            MaBan = (int)r["MaBan"],
                            GioBatDau = Convert.ToDateTime(r["GioBatDau"]),
                            TienGioChoi = (decimal)r["TienGioChoi"],
                            TienDichVu = (decimal)r["TienDichVu"],
                            GiamGia = (decimal)r["GiamGia"],
                            TrangThai = (bool)r["TrangThai"]
                        };
                    }
                }
            }
            return null;
        }

        // Disconnected Model: SqlDataAdapter + DataTable
        public DataTable GetChiTietHoaDon(int maHD)
        {
            string sql = @"
                SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia,
                       (ct.SoLuong * ct.DonGia) AS ThanhTien
                FROM ChiTietHoaDon ct
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE ct.MaHD = @MaHD";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ThemHoacCapNhatMon(int maHD, int maDV, int soLuong, decimal donGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string checkSql = "SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@MaHD", maHD);
                checkCmd.Parameters.AddWithValue("@MaDV", maDV);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    string updateSql = "UPDATE ChiTietHoaDon SET SoLuong = SoLuong + @SoLuong WHERE MaHD = @MaHD AND MaDV = @MaDV";
                    SqlCommand updateCmd = new SqlCommand(updateSql, conn);
                    updateCmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    updateCmd.Parameters.AddWithValue("@MaHD", maHD);
                    updateCmd.Parameters.AddWithValue("@MaDV", maDV);
                    return updateCmd.ExecuteNonQuery() > 0;
                }
                else
                {
                    string insertSql = "INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)";
                    SqlCommand insertCmd = new SqlCommand(insertSql, conn);
                    insertCmd.Parameters.AddWithValue("@MaHD", maHD);
                    insertCmd.Parameters.AddWithValue("@MaDV", maDV);
                    insertCmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    insertCmd.Parameters.AddWithValue("@DonGia", donGia);
                    return insertCmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool GiamHoacXoaMon(int maHD, int maDV, int soLuongGiam)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string getSql = "SELECT SoLuong FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                SqlCommand getCmd = new SqlCommand(getSql, conn);
                getCmd.Parameters.AddWithValue("@MaHD", maHD);
                getCmd.Parameters.AddWithValue("@MaDV", maDV);
                object res = getCmd.ExecuteScalar();
                if (res == null) return false;

                int hienTai = (int)res;
                if (hienTai - soLuongGiam <= 0)
                {
                    string delSql = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                    SqlCommand delCmd = new SqlCommand(delSql, conn);
                    delCmd.Parameters.AddWithValue("@MaHD", maHD);
                    delCmd.Parameters.AddWithValue("@MaDV", maDV);
                    return delCmd.ExecuteNonQuery() > 0;
                }
                else
                {
                    string updSql = "UPDATE ChiTietHoaDon SET SoLuong = SoLuong - @SoLuongGiam WHERE MaHD = @MaHD AND MaDV = @MaDV";
                    SqlCommand updCmd = new SqlCommand(updSql, conn);
                    updCmd.Parameters.AddWithValue("@SoLuongGiam", soLuongGiam);
                    updCmd.Parameters.AddWithValue("@MaHD", maHD);
                    updCmd.Parameters.AddWithValue("@MaDV", maDV);
                    return updCmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Nghiệp vụ Thanh toán sử dụng SqlTransaction đảm bảo toàn vẹn dữ liệu
        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGio, decimal tienDV, decimal giamGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // 1. Cập nhật HoaDon
                    string sqlHD = @"
                        UPDATE HoaDon
                        SET GioKetThuc = @GioKetThuc,
                            TienGioChoi = @TienGio,
                            TienDichVu = @TienDV,
                            GiamGia = @GiamGia,
                            TrangThai = 1
                        WHERE MaHD = @MaHD";
                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn, transaction);
                    cmdHD.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                    cmdHD.Parameters.AddWithValue("@TienGio", tienGio);
                    cmdHD.Parameters.AddWithValue("@TienDV", tienDV);
                    cmdHD.Parameters.AddWithValue("@GiamGia", giamGia);
                    cmdHD.Parameters.AddWithValue("@MaHD", maHD);
                    cmdHD.ExecuteNonQuery();

                    // 2. Lấy danh sách ChiTietHoaDon & trừ kho (trừ Phụ kiện)
                    string sqlCT = @"
                        SELECT ct.MaDV, ct.SoLuong, m.LoaiDV, m.TonKho, m.TenDV
                        FROM ChiTietHoaDon ct
                        INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                        WHERE ct.MaHD = @MaHD";
                    SqlCommand cmdCT = new SqlCommand(sqlCT, conn, transaction);
                    cmdCT.Parameters.AddWithValue("@MaHD", maHD);

                    DataTable dtCT = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmdCT))
                    {
                        da.Fill(dtCT);
                    }

                    foreach (DataRow row in dtCT.Rows)
                    {
                        string loaiDV = row["LoaiDV"].ToString();
                        if (!loaiDV.Equals("Phụ kiện", StringComparison.OrdinalIgnoreCase))
                        {
                            int maDV = (int)row["MaDV"];
                            int soLuong = (int)row["SoLuong"];
                            int tonKho = (int)row["TonKho"];
                            if (tonKho < soLuong)
                            {
                                throw new Exception($"Mặt hàng '{row["TenDV"]}' không đủ tồn kho (Còn {tonKho}, cần {soLuong}).");
                            }

                            string sqlKho = "UPDATE MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV";
                            SqlCommand cmdKho = new SqlCommand(sqlKho, conn, transaction);
                            cmdKho.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdKho.Parameters.AddWithValue("@MaDV", maDV);
                            cmdKho.ExecuteNonQuery();
                        }
                    }

                    // 3. Cập nhật BanBida về Trống
                    string sqlBan = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                    SqlCommand cmdBan = new SqlCommand(sqlBan, conn, transaction);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    // 4. Commit
                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
