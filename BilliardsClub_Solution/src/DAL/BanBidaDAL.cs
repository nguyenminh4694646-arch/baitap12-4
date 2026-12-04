using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetDanhSachBan()
        {
            var list = new List<BanBidaDTO>();
            string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       (SELECT TOP 1 GioBatDau FROM HoaDon h WHERE h.MaBan = b.MaBan AND h.TrangThai = 0) AS GioBatDau
                FROM BanBida b";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new BanBidaDTO
                        {
                            MaBan = (int)r["MaBan"],
                            TenBan = r["TenBan"].ToString(),
                            LoaiBan = r["LoaiBan"].ToString(),
                            GiaTheoGio = (decimal)r["GiaTheoGio"],
                            TrangThai = r["TrangThai"].ToString(),
                            GioBatDau = r["GioBatDau"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["GioBatDau"])
                        });
                    }
                }
            }
            return list;
        }

        public bool MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlHD = "INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (@MaBan, GETDATE(), 0)";
                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn, tran);
                    cmdHD.Parameters.AddWithValue("@MaBan", maBan);
                    cmdHD.ExecuteNonQuery();

                    string sqlBan = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan";
                    SqlCommand cmdBan = new SqlCommand(sqlBan, conn, tran);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public bool ChuyenBan(int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlHD = "UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaBan = @MaBanCu AND TrangThai = 0";
                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn, tran);
                    cmdHD.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmdHD.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmdHD.ExecuteNonQuery();

                    string sqlBanCu = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu";
                    SqlCommand cmdCu = new SqlCommand(sqlBanCu, conn, tran);
                    cmdCu.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmdCu.ExecuteNonQuery();

                    string sqlBanMoi = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi";
                    SqlCommand cmdMoi = new SqlCommand(sqlBanMoi, conn, tran);
                    cmdMoi.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmdMoi.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public DataTable GetMenuDataTable()
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MenuDichVu", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ThemDichVuMenu(MenuDichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatDichVuMenu(MenuDichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "UPDATE MenuDichVu SET TenDV=@TenDV, LoaiDV=@LoaiDV, DonGia=@DonGia, TonKho=@TonKho WHERE MaDV=@MaDV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDV", dv.MaDV);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDichVuMenu(int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "DELETE FROM MenuDichVu WHERE MaDV=@MaDV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
