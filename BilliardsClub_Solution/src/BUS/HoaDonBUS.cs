using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();

        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan) => dal.GetHoaDonChuaThanhToan(maBan);

        public DataTable GetChiTietHoaDon(int maHD) => dal.GetChiTietHoaDon(maHD);

        public bool ThemMon(int maHD, MenuDichVuDTO mon, int soLuong, int soLuongDaGoiTrongHD)
        {
            if (soLuong <= 0) throw new Exception("Số lượng gọi phải lớn hơn 0.");

            // Kiểm tra tồn kho đối với Đồ ăn & Đồ uống
            if (!mon.LoaiDV.Equals("Phụ kiện", StringComparison.OrdinalIgnoreCase))
            {
                if (soLuong + soLuongDaGoiTrongHD > mon.TonKho)
                {
                    throw new Exception($"Không đủ tồn kho! '{mon.TenDV}' chỉ còn {mon.TonKho} sản phẩm.");
                }
            }
            return dal.ThemHoacCapNhatMon(maHD, mon.MaDV, soLuong, mon.DonGia);
        }

        public bool GiamHoacXoaMon(int maHD, int maDV, int soLuongGiam)
        {
            if (soLuongGiam <= 0) throw new Exception("Số lượng giảm phải > 0.");
            return dal.GiamHoacXoaMon(maHD, maDV, soLuongGiam);
        }

        // Quy tắc tính giờ làm tròn block 15 phút (tối thiểu 15 phút = 0.25h)
        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio)
        {
            double tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut < 0) tongPhut = 0;

            int soBlock15Phut = (int)Math.Ceiling(tongPhut / 15.0);
            if (soBlock15Phut < 1) soBlock15Phut = 1;

            decimal soGioTinhTien = soBlock15Phut * 0.25m;
            return Math.Round(soGioTinhTien * giaTheoGio, 0);
        }

        public bool ThanhToan(int maHD, int maBan, DateTime gioKetThuc, decimal tienGio, decimal tienDV, decimal giamGia)
        {
            if (giamGia < 0) throw new Exception("Giảm giá không được âm.");
            if (giamGia > tienGio + tienDV) throw new Exception("Giảm giá không được vượt quá tổng hóa đơn.");
            return dal.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGio, tienDV, giamGia);
        }
    }
}
