using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ThongKeDAL
    {
        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            string sql = @"
                SELECT CAST(h.GioKetThuc AS DATE) AS Ngay,
                       COUNT(h.MaHD) AS SoHoaDon,
                       ISNULL(SUM(h.TienGioChoi), 0) AS TongTienGio,
                       ISNULL(SUM(h.TienDichVu), 0) AS TongTienDichVu,
                       ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongDoanhThu
                FROM HoaDon h
                INNER JOIN BanBida b ON h.MaBan = b.MaBan
                WHERE h.TrangThai = 1
                  AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                  AND (@LoaiBan = N'Tất cả bàn' OR b.LoaiBan = @LoaiBan)
                GROUP BY CAST(h.GioKetThuc AS DATE)
                ORDER BY Ngay ASC";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@LoaiBan", loaiBan);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetTyTrongLoaiBan(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT b.LoaiBan,
                       ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS DoanhThu
                FROM HoaDon h
                INNER JOIN BanBida b ON h.MaBan = b.MaBan
                WHERE h.TrangThai = 1
                  AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                GROUP BY b.LoaiBan";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan,
                       COUNT(h.MaHD) AS SoLuotMo,
                       ISNULL(ROUND(SUM(DATEDIFF(MINUTE, h.GioBatDau, h.GioKetThuc)) / 60.0, 1), 0) AS TongGioChoi,
                       ISNULL(SUM(h.TienGioChoi), 0) AS DoanhThuGio,
                       ISNULL(SUM(h.TienDichVu), 0) AS DoanhThuDichVu,
                       ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongCong
                FROM BanBida b
                LEFT JOIN HoaDon h ON b.MaBan = h.MaBan
                     AND h.TrangThai = 1
                     AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                WHERE (@LoaiBan = N'Tất cả bàn' OR b.LoaiBan = @LoaiBan)
                GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                ORDER BY TongCong DESC";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@LoaiBan", loaiBan);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT TOP 5 m.TenDV,
                       SUM(ct.SoLuong) AS TongSoLuong,
                       SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon h ON ct.MaHD = h.MaHD
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE h.TrangThai = 1
                  AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                GROUP BY m.TenDV
                ORDER BY TongSoLuong DESC";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetPhanBoKhungGio(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT
                    CASE
                        WHEN DATEPART(HOUR, GioBatDau) >= 8 AND DATEPART(HOUR, GioBatDau) < 12 THEN N'08h - 12h (Sáng)'
                        WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'12h - 18h (Chiều)'
                        ELSE N'18h - 24h (Tối)'
                    END AS KhungGio,
                    COUNT(MaHD) AS SoLuot
                FROM HoaDon
                WHERE TrangThai = 1
                  AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                GROUP BY
                    CASE
                        WHEN DATEPART(HOUR, GioBatDau) >= 8 AND DATEPART(HOUR, GioBatDau) < 12 THEN N'08h - 12h (Sáng)'
                        WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'12h - 18h (Chiều)'
                        ELSE N'18h - 24h (Tối)'
                    END";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCanhBaoTonKho()
        {
            string sql = @"
                SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho,
                       CASE
                           WHEN LoaiDV = N'Phụ kiện' THEN N'An toàn (Không trừ kho)'
                           WHEN TonKho <= 5 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                           WHEN TonKho <= 10 THEN N'SẮP HẾT HÀNG'
                           ELSE N'An toàn'
                       END AS TrangThaiCanhBao
                FROM MenuDichVu
                WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= 10
                ORDER BY TonKho ASC";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
