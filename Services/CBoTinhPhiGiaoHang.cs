using System.Linq;
using OOP_MasterAlone_WPF_Upgrade.Models;

namespace OOP_MasterAlone_WPF_Upgrade.Services
{
    public class CBoTinhPhiGiaoHang
    {
        private readonly CBangGiaVanChuyen bangGiaVanChuyen;

        public CBoTinhPhiGiaoHang(CBangGiaVanChuyen bangGiaVanChuyen)
        {
            this.bangGiaVanChuyen = bangGiaVanChuyen;
        }

        public CChiTietPhiGiaoHang tinhPhiGiaoHang(CDonHang donHang)
        {
            decimal canNangTinhCuoc = donHang.DanhSachChiTietDonHang.Sum(x => x.tinhCanNangTinhCuoc());
            if (canNangTinhCuoc <= 0)
            {
                canNangTinhCuoc = 0.5m;
            }

            decimal canNangDaLamTron = bangGiaVanChuyen.lamTronCanNangLenNuaKg(canNangTinhCuoc);
            decimal phiTheoBangGia = bangGiaVanChuyen.tinhPhiTheoBangGia(canNangDaLamTron, donHang.ThongTinGiaoHang.VungGiaoHang.MaVung);
            decimal phiTheoLoaiHang = donHang.DanhSachChiTietDonHang.Sum(x => x.tinhPhiTheoLoaiHang());
            decimal phiPhuongThuc = donHang.ThongTinGiaoHang.PhuongThucGiaoHang.tinhPhiPhuongThuc(phiTheoBangGia);
            decimal phuPhiNhienLieu = phiTheoBangGia * 0.05m;
            decimal phuPhiVuotTrongLuong = bangGiaVanChuyen.tinhPhuPhiVuotTrongLuong(canNangDaLamTron);
            decimal phuPhiVungSauVungXa = donHang.ThongTinGiaoHang.DiaChiGiaoHang.LaVungSauVungXa ? phiTheoBangGia * 0.15m : 0m;
            decimal phuPhiHangDacBiet = donHang.DanhSachChiTietDonHang.Sum(x => x.SanPham.tinhPhuPhiHangDacBiet(x.SoLuong));
            decimal phiChuaVat = phiTheoBangGia + phiTheoLoaiHang + phiPhuongThuc + phuPhiNhienLieu + phuPhiVuotTrongLuong + phuPhiVungSauVungXa + phuPhiHangDacBiet;
            decimal vat = CThueVat.tinhTienVat(phiChuaVat);

            return new CChiTietPhiGiaoHang
            {
                CanNangTinhCuoc = canNangDaLamTron,
                MaVung = donHang.ThongTinGiaoHang.VungGiaoHang.MaVung,
                PhiTheoBangGia = phiTheoBangGia,
                PhiTheoLoaiHang = phiTheoLoaiHang,
                PhiPhuongThucGiaoHang = phiPhuongThuc,
                PhuPhiNhienLieu = phuPhiNhienLieu,
                PhuPhiVuotTrongLuong = phuPhiVuotTrongLuong,
                PhuPhiVungSauVungXa = phuPhiVungSauVungXa,
                PhuPhiHangDacBiet = phuPhiHangDacBiet,
                PhiGiaoHangChuaVat = phiChuaVat,
                VatGiaoHang = vat,
                PhiGiaoHangSauVat = phiChuaVat + vat
            };
        }
    }
}
