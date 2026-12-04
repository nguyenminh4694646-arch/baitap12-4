using System;
using System.Data;
using DAL;

namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
            => dal.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);

        public DataTable GetTyTrongLoaiBan(DateTime tuNgay, DateTime denNgay)
            => dal.GetTyTrongLoaiBan(tuNgay, denNgay);

        public DataTable GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
            => dal.GetHieuSuatTungBan(tuNgay, denNgay, loaiBan);

        public DataTable GetTop5DichVu(DateTime tuNgay, DateTime denNgay)
            => dal.GetTop5DichVuBanChay(tuNgay, denNgay);

        public DataTable GetPhanBoKhungGio(DateTime tuNgay, DateTime denNgay)
            => dal.GetPhanBoKhungGio(tuNgay, denNgay);

        public DataTable GetCanhBaoTonKho()
            => dal.GetCanhBaoTonKho();
    }
}
