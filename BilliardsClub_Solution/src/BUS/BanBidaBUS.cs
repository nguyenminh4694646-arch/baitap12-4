using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL dal = new BanBidaDAL();

        public List<BanBidaDTO> GetDanhSachBan() => dal.GetDanhSachBan();

        public bool MoBan(BanBidaDTO ban)
        {
            if (ban == null) throw new Exception("Vui lòng chọn bàn.");
            if (ban.TrangThai != "Trống") throw new Exception("Chỉ được mở bàn đang ở trạng thái Trống.");
            return dal.MoBan(ban.MaBan);
        }

        public bool ChuyenBan(BanBidaDTO banCu, BanBidaDTO banMoi)
        {
            if (banCu == null || banMoi == null) throw new Exception("Vui lòng chọn bàn nguồn và bàn đích.");
            if (banCu.TrangThai != "Đang chơi") throw new Exception("Bàn hiện tại chưa mở.");
            if (banMoi.TrangThai != "Trống") throw new Exception("Bàn chuyển đến phải đang Trống.");
            return dal.ChuyenBan(banCu.MaBan, banMoi.MaBan);
        }

        public DataTable GetMenu() => dal.GetMenuDataTable();

        public bool ThemMenu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV)) throw new Exception("Tên dịch vụ không được trống.");
            if (dv.DonGia < 0 || dv.TonKho < 0) throw new Exception("Đơn giá và tồn kho phải >= 0.");
            return dal.ThemDichVuMenu(dv);
        }

        public bool SuaMenu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV)) throw new Exception("Tên dịch vụ không được trống.");
            return dal.CapNhatDichVuMenu(dv);
        }

        public bool XoaMenu(int maDV) => dal.XoaDichVuMenu(maDV);
    }
}
